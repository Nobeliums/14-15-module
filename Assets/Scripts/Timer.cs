using UnityEngine;

public class Timer
{
	private const float TimeStep = 1.0f;

	public float TimeLeft { get; private set; }

	private float _timeStepConter;
	private float _startTimer;

	public Timer(float startTimeInSeconds)
	{
		_startTimer = startTimeInSeconds;
		RestartTimer();
	}

	public void RestartTimer()
	{
		TimeLeft = _startTimer;
	}

	public void TimePassed(float time)
	{
		TimeLeft -= time;
		_timeStepConter += time;

		if (_timeStepConter >= TimeStep)
		{
			TimeLeft -= Time.deltaTime;
			_timeStepConter += Time.deltaTime;
		}
	}
}