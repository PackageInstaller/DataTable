using System;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.Game;

public class UITransition
{
	public enum Phase
	{
		Start,
		Loop,
		End
	}

	private GameObject[] _phaseGoList;

	private float[] _durations;

	private uint _delayTimer;

	private bool _isShow;

	public GameObject gameObject { get; private set; }

	public int phase { get; private set; } = -1;

	public event Action<bool> onChangeVisible;

	public UITransition(GameObject go)
	{
		this.gameObject = go;
		Canvas component = this.gameObject.GetComponent<Canvas>();
		component.overrideSorting = true;
		component.sortingLayerName = EUILayer.Top.ToString();
		component.sortingOrder = 32767;
		Phase[] array = (Phase[])Enum.GetValues(typeof(Phase));
		_phaseGoList = new GameObject[array.Length];
		_durations = new float[array.Length];
		Phase[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			Phase phase = array2[i];
			GameObject gameObject = go.transform.Find(phase.ToString()).gameObject;
			int num = (int)phase;
			_phaseGoList[num] = gameObject;
			Animation component2 = gameObject.GetComponent<Animation>();
			_durations[num] = ((component2 != null) ? component2.clip.length : 0f);
			gameObject.SetActive(value: false);
		}
	}

	public void Start()
	{
		ShowPhase(0);
		DelayShowPhase(Phase.Loop, _durations[0]).Forget();
	}

	public void Loop()
	{
		ShowPhase(1);
	}

	public void End()
	{
		ShowPhase(2);
		DelayHide(_durations[2]).Forget();
	}

	public void Hide()
	{
		ShowPhase(-1);
	}

	private void ShowPhase(int phase)
	{
		this.phase = phase;
		if (_delayTimer != 0)
		{
			_delayTimer.StopTimer();
			_delayTimer = 0u;
		}
		for (int i = 0; i < _phaseGoList.Length; i++)
		{
			_phaseGoList[i].SetActive(i == phase);
		}
		bool isShow = _isShow;
		_isShow = phase >= 0 && phase < _phaseGoList.Length;
		if (_isShow != isShow)
		{
			onChangeVisible?.Invoke(_isShow);
		}
	}

	private async UniTaskVoid DelayShowPhase(Phase phase, float delaySeconds)
	{
		try
		{
			_delayTimer = ManagerCenter.Timer.StartOneTimer(delaySeconds);
			await _delayTimer.AwaitTimer();
			_delayTimer = 0u;
			ShowPhase((int)phase);
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
	}

	private async UniTaskVoid DelayHide(float delaySeconds)
	{
		try
		{
			_delayTimer = ManagerCenter.Timer.StartOneTimer(delaySeconds);
			await _delayTimer.AwaitTimer();
			_delayTimer = 0u;
			Hide();
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
	}
}
