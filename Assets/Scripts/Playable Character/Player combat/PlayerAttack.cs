using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{

    public PlayerData PlayerData;
    [SerializeField] private float AttackCooldown = 1f;
    [SerializeField] private GameObject Attacks;
    private float lastAttackTime = -Mathf.Infinity;

    private void OnEnable()
    {
        GameEventsManager.instance.inputEvents.OnAttackPressed += AttackPlayer;
    }

    private void OnDisable()
    {
        GameEventsManager.instance.inputEvents.OnAttackPressed -= AttackPlayer;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void PlayerAttacking()
    {
        Instantiate(Attacks, transform.position, transform.rotation);
    }
    public void TakeDamage(float damage)
    {
        if (damage <= 0f) 
        {
            return;
        }

        PlayerData.CurrentHealth = Mathf.Max(PlayerData.CurrentHealth - damage, 0f);

        GameEventsManager.instance.combatEvents.PlayerHealthChanged(PlayerData.CurrentHealth, PlayerData.MaxHealth);
    }
    private void OnTriggerEnter(Collider other)
    {

    }
    private void AttackPlayer(InputEventContext inputEventContext)
    {
        //if (!context.performed) return;
        if (Time.time - lastAttackTime < AttackCooldown) return;

        PlayerAttacking();
        lastAttackTime = Time.time;
    }
}
