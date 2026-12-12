using UnityEngine;

public class FallingCoin : MonoBehaviour
{
    [Header("掉落物設定")]
    [SerializeField] private int moneyValue = 10;
    [SerializeField] private float fallSpeed = 5f;
    [SerializeField] private float destroyY = -5f;

    private GameDirector director;
    private bool isGameOver = false;

    public void Initialize(GameDirector gameDirector, float speed, int value)
    {
        director = gameDirector;
        fallSpeed = speed;
        moneyValue = value;
    }

    public void SetGameOver()
    {
        isGameOver = true;
    }

    private void Update()
    {
        if (isGameOver) return;

        // 由上往下移動
        transform.Translate(Vector3.down * (fallSpeed * Time.deltaTime), Space.World);

        // 掉出畫面下方自動銷毀
        if (transform.position.y < destroyY)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isGameOver) return;

        if (other.CompareTag("Player"))
        {
            if (director != null)
            {
                director.AddMoney(moneyValue);
            }
            Destroy(gameObject);
        }
    }
}