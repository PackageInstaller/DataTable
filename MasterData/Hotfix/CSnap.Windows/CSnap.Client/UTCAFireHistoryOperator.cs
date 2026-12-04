using System;
using System.Collections.Generic;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class UTCAFireHistoryOperator : IUTCAMonoOperator<UTCAFireHistoryParam>, IUTCAMonoOperatorBase, IResetable, IUTCARequestData, IUTCATickable
{
	public UTCAFireHistoryConfig Config;

	private UTCAAmmoDataCollection _ammoDataCollection;

	private UTCAReloadDataCollection _reloadDataCollection;

	private UTCAWeaponBaseDataCollection _wpDataCollection;

	private float curAnimStopTime;

	private bool AnimRasingAlpha;

	private float AnimCurAlpha = 1f;

	private bool reloading;

	private bool lowAmmo;

	private bool highDistance;

	private bool highSpread;

	public void RequestProgressDataCollection(UTCAController controller)
	{
		_ammoDataCollection = controller.RequestProgressDataCollection<UTCAAmmoDataCollection>();
		_wpDataCollection = controller.RequestProgressDataCollection<UTCAWeaponBaseDataCollection>();
		_reloadDataCollection = controller.RequestProgressDataCollection<UTCAReloadDataCollection>();
	}

	public void Init()
	{
		Config.reloadText.SetText(Config.reloadTextID);
		Config.lowAmmoText.SetText(Config.lowAmmoTextID);
		Config.highDistanceText.SetText(Config.highDistanceTextID);
		Config.highSpreadText.SetText(Config.highSpreadTextID);
	}

	public void OperateMono(UTCAFireHistoryParam param)
	{
		CheckState();
	}

	private void SetReloadingState(bool newValue)
	{
		Config.reloadCanvasGroup.alpha = (newValue ? 1 : 0);
		reloading = newValue;
		if (newValue)
		{
			curAnimStopTime = Config.StopTime;
		}
	}

	private void SetLowAmmoState(bool newValue)
	{
		Config.lowAmmoCanvasGroup.alpha = (newValue ? 1 : 0);
		lowAmmo = newValue;
		if (newValue)
		{
			curAnimStopTime = Config.StopTime;
		}
	}

	private void SetHighDistanceState(bool newValue)
	{
		Config.highDistanceCanvasGroup.alpha = (newValue ? 1 : 0);
		highDistance = newValue;
		if (newValue)
		{
			curAnimStopTime = Config.StopTime;
		}
	}

	private void SetHighSpreadState(bool newValue)
	{
		Config.highSpreadCanvasGroup.alpha = (newValue ? 1 : 0);
		highSpread = newValue;
		if (newValue)
		{
			curAnimStopTime = Config.StopTime;
		}
	}

	public void CheckState()
	{
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		if (_wpDataCollection.fireLogic != null && _wpDataCollection.weapon != null && !WeaponStateUtil.GetWeaponIsFireState(_wpDataCollection.weapon) && _ammoDataCollection != null && (float)_ammoDataCollection.curAmmoCount <= (float)_ammoDataCollection.maxAmmoCount * Config.LowAmmoPercent)
		{
			SetLowAmmoState(newValue: true);
			SetHighDistanceState(newValue: false);
			SetHighSpreadState(newValue: false);
			return;
		}
		SetLowAmmoState(newValue: false);
		bool flag = false;
		if (_wpDataCollection.fireLogic != null && _wpDataCollection.weapon != null && WeaponStateUtil.GetWeaponIsFireState(_wpDataCollection.weapon) && _wpDataCollection.fireLogic.DistanceList.Count >= Config.HighDistanceAmount)
		{
			while (_wpDataCollection.fireLogic.DistanceList.Count > Config.HighDistanceAmount && _wpDataCollection.fireLogic.DistanceList.Count > 0)
			{
				_wpDataCollection.fireLogic.DistanceList.Dequeue();
			}
			int num = 0;
			flag = true;
			Enumerator<float> enumerator = _wpDataCollection.fireLogic.DistanceList.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					float current = enumerator.Current;
					if (Config.HighDistance > current)
					{
						flag = false;
						break;
					}
					num++;
					if (num >= Config.HighDistanceAmount)
					{
						break;
					}
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
		}
		SetHighDistanceState(flag);
		if (flag)
		{
			SetHighSpreadState(newValue: false);
			return;
		}
		bool highSpreadState = false;
		if (_wpDataCollection.fireLogic != null && WeaponStateUtil.GetWeaponIsFireState(_wpDataCollection.weapon) && _wpDataCollection.fireLogic.SpreadList.Count >= Config.HighSpreadAmount)
		{
			while (_wpDataCollection.fireLogic.SpreadList.Count > Config.HighSpreadAmount && _wpDataCollection.fireLogic.SpreadList.Count > 0)
			{
				_wpDataCollection.fireLogic.SpreadList.Dequeue();
			}
			int num2 = 0;
			highSpreadState = true;
			Enumerator<float> enumerator = _wpDataCollection.fireLogic.SpreadList.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					float current2 = enumerator.Current;
					if (Config.HighSpread > current2)
					{
						highSpreadState = false;
						break;
					}
					num2++;
					if (num2 >= Config.HighSpreadAmount)
					{
						break;
					}
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
		}
		SetHighSpreadState(highSpreadState);
	}

	public void TickProgress()
	{
		if ((reloading || lowAmmo || highDistance || highSpread) && curAnimStopTime > 0f)
		{
			curAnimStopTime -= Time.deltaTime;
			DoAnim();
		}
		else if (Config.animCG.alpha != 0f)
		{
			Config.animCG.alpha = 0f;
		}
	}

	public void DoAnim()
	{
		if (AnimRasingAlpha)
		{
			AnimCurAlpha += Time.deltaTime * Config.Speed;
			Config.animCG.alpha = AnimCurAlpha;
			if (AnimCurAlpha >= 1f)
			{
				AnimRasingAlpha = false;
			}
		}
		else
		{
			AnimCurAlpha -= Time.deltaTime * Config.Speed;
			Config.animCG.alpha = AnimCurAlpha;
			if (AnimCurAlpha <= 0f)
			{
				AnimRasingAlpha = true;
			}
		}
	}

	public void Dispose()
	{
		AnimRasingAlpha = false;
		AnimCurAlpha = 1f;
		reloading = false;
		lowAmmo = false;
		highDistance = false;
		highSpread = false;
		curAnimStopTime = 0f;
		_ammoDataCollection = null;
	}

	public void Reset()
	{
	}
}
