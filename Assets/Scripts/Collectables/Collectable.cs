using System;
using UnityEngine;
using UnityEngine.UIElements;

public abstract class Collectable : MonoBehaviour
{
	[field: SerializeField] public string Name { get; private set; }

	public float LifeTime { get; set; }
	public bool IsCollect { get; set; } = false;
	
	[SerializeField] protected ParticleSystem _useEffect;

	private MeshRenderer _model;

	private bool _isUsed = false;
	private Timer _destroyTimer;
	private Timer _lifeTimer;

	private void Start()
	{
		_lifeTimer = new Timer(LifeTime);
	}

	private void Update()
	{
		if (_isUsed)
		{
			_destroyTimer.TimePassed(Time.deltaTime);
			
			if (_destroyTimer.TimeLeft <= 0.0f)
				Destroy(gameObject);
		}
		
		_lifeTimer.TimePassed(Time.deltaTime);

		if (IsCollect == false && _lifeTimer.TimeLeft <= 0.0f)
			Destroy(gameObject);
	}

	public void UseTo(GameObject entity)
	{
		ProcessUseEffect();
		Use(entity);
	}

	protected abstract void Use(GameObject entity);

	protected PlayerController GetPlayerEntity(GameObject entity) => entity.GetComponent<PlayerController>();

	private void ProcessUseEffect()
	{
		_destroyTimer = new Timer(_useEffect.main.startLifetime.constant);

		_model = GetComponent<MeshRenderer>();
		_model.enabled = false;
		_useEffect.Play();

		_isUsed = true;
	}
}