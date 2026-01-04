namespace C3POHelp.Game_Domain;

public class HealthSystem
{
    private int _currentHealth;
    private int _maxHealth = 100;



    public HealthSystem(int initialHealth)
    {
        _currentHealth = initialHealth;

    }

    public int CurrentHealth
    {
        get { return _currentHealth; }
    }

    public bool IsAlive
    {
        get
        {
            return _currentHealth > 0;
        }
    }

    public void TakeDamage(int damageAmount)
    {
        if (damageAmount <= 0 || !IsAlive) return;

        _currentHealth -= damageAmount;
        if (_currentHealth <= 0)
        {
            _currentHealth = 0;
            Death();
        }

    }
    public void Heal(int healAmount)
    {
        if (IsAlive && _currentHealth < _maxHealth)
            _currentHealth += healAmount;

        if (_currentHealth > _maxHealth)
        {
            _currentHealth = _maxHealth;
        }
    }

    public void Death()
    {
    }
}
