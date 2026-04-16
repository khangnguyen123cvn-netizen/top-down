using UnityEngine;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer; 
    [SerializeField] private float maxHp = 100f;
    private float currentHp;
    [SerializeField] private Image hpBar;
    [SerializeField] private GameManager gameManager;
    private void Awake()
    {
      rb=GetComponent<Rigidbody2D>(); 
      spriteRenderer=GetComponent<SpriteRenderer>();
    }
    void Start()
    {
       currentHp =maxHp;
       UpdateHpBar();
    }

    // Update is called once per frame
    void Update()
    {
       MovePlayer(); 
    }
    void MovePlayer()
    {
        Vector2 playerInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        rb.linearVelocity = playerInput.normalized * moveSpeed;
        if (playerInput.x < 0)
        {
            spriteRenderer.flipX = true;
        }
        else if (playerInput.x > 0)
        {
            spriteRenderer.flipX = false;
        }
        
    }
    public void TakeDamage(float damage)
    {
        currentHp -= damage;
        currentHp = Mathf.Max(currentHp, 0);
        UpdateHpBar();
        Debug.Log(currentHp);
        if(currentHp <= 0)
        {
            Die();
        }
    }
    private void Die()
    {
        gameManager.gameovermenu();
    }
    private void UpdateHpBar()
    {
        hpBar.fillAmount=currentHp / maxHp;
    }
}
