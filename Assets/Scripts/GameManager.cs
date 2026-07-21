using System.Collections;
using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Customizables")]
    [SerializeField]
    private GameObject ringPrefab;
    [SerializeField]
    private GameObject fighterJetPrefab;
    [SerializeField]
    private float ringSpawnInterval = 0.4F;
    [SerializeField]
    private float cameraZOffset = 30f;
    [SerializeField]
    private float speed = 50f;
    [SerializeField]
    private float boundaryX = 4f;
    [SerializeField]
    private GameObject playerSpawnPoint;
    [Header("Monitor Only")]
    [SerializeField]
    private Player player;
    [SerializeField]
    private Camera camera;
    [SerializeField]
    private GameState gameState;
    private LinkedList<Ring> activeRings = new LinkedList<Ring>();
    private LinkedList<Ring> inactiveRings = new LinkedList<Ring>();
    private TextMeshProUGUI timerText, pointsText;

    private void OnValidate()
    {
        camera = Camera.main;
    }

    private void FixedUpdate()
    {
        if (player != null)
        {
            camera.transform.position = new Vector3(camera.transform.position.x, camera.transform.position.y, player.transform.position.z - cameraZOffset);
        }
    }

    public void StartGame(AbstractUIMenu uIMenuStartGame, TextMeshProUGUI timerText, TextMeshProUGUI pointsText)
    {
        gameObject.SetActive(true);
        this.timerText = timerText;
        this.pointsText = pointsText;
        gameState.Reset();
        timerText.text = gameState.gameDuration.ToString();
        pointsText.text = gameState.currentPoints.ToString();
        StartCoroutine(SpawnRings());
        StartCoroutine(StartTimer(uIMenuStartGame));
        if (player == null)
        {
            player = Instantiate(fighterJetPrefab, playerSpawnPoint.transform.position, Quaternion.identity).GetComponent<Player>();
            player.Init(() =>
            {
                gameState.currentPoints++;
                pointsText.text = gameState.currentPoints.ToString();
            }, speed, boundaryX);
        }
        else
        {
            player.transform.position = playerSpawnPoint.transform.position;
            player.gameObject.SetActive(true);
        }
    }

    /// <summary>
    /// Starts the game timer and updates the timer text until the game duration is reached, then deactivates the game and activates the specified UI menu.
    /// </summary>
    /// <param name="uIMenuStartGame"></param>
    /// <returns></returns>
    private IEnumerator StartTimer(AbstractUIMenu uIMenuStartGame)
    {
        float countDown = gameState.gameDuration;
        while (countDown > 0)
        {
            countDown -= Time.deltaTime;
            timerText.text = ((int)(Mathf.Max(0, countDown))).ToString();
            yield return null;
        }
        uIMenuStartGame.SetActiveAndDeactivateAllOtherUIMenus();
        gameObject.SetActive(false);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    private IEnumerator SpawnRings()
    {
        Ring ring;
        while (gameObject.activeSelf)
        {
            if (inactiveRings.Count > 0)
            {
                ring = inactiveRings.First.Value;
                ring.gameObject.SetActive(true);
                inactiveRings.RemoveFirst();
                activeRings.AddLast(ring);
                ring.node = activeRings.Last;
            }
            else
            {
                ring = Instantiate(ringPrefab).GetComponent<Ring>();
                activeRings.AddLast(ring);
                ring.node = activeRings.Last;
                ring.onDisableDelegate = (LinkedListNode<Ring> node) =>
                {
                    activeRings.Remove(node);
                    inactiveRings.AddLast(node.Value);
                };
            }
            Vector3 ringSpawnPosition = camera.transform.position + camera.transform.forward * (cameraZOffset * 2);
            ringSpawnPosition.y = playerSpawnPoint.transform.position.y;
            ringSpawnPosition.x = Random.Range(-boundaryX, boundaryX);
            ring.transform.position = ringSpawnPosition;
            yield return new WaitForSeconds(ringSpawnInterval);
        }
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        while (activeRings.Count != 0)
        {
            activeRings.First.Value.gameObject.SetActive(false);
        }
        player.gameObject.SetActive(false);
    }
}

/// <summary>
/// Represents the state of the game, including the duration and current points.
/// </summary>
[System.Serializable]
public class GameState
{
    public float gameDuration = 10f;
    public int currentPoints = 0;

    public void Reset() { currentPoints = 0; }
}
