using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class UTCASpreadRotateOperator_NewConfig : IUTCAMonoOperator<UTCASpreadParam>, IUTCAMonoOperatorBase, IResetable, IUTCATickable
{
	private enum NoneSpreadActive
	{
		BeforeInit,
		Active,
		Disactive
	}

	public UTCASpreadRotateConfig config;

	private float targetValue;

	private float percet;

	private float velocity;

	private NoneSpreadActive cacheActive;

	public void Init()
	{
	}

	public void OperateMono(UTCASpreadParam param)
	{
		if (!(config == null) && !(config.SpreadMax <= 0f))
		{
			float num = Mathf.InverseLerp(config.SpreadMin, config.SpreadMax, param.m_TotalSpread_Final);
			targetValue = num;
		}
	}

	public void TickProgress()
	{
		if (!(config == null) && !Mathf.Approximately(targetValue, percet))
		{
			percet = Mathf.SmoothDamp(percet, targetValue, ref velocity, config.smoothTime);
			float num = Mathf.Lerp(0f, 1f, percet);
			SetSpreadRotate(num);
			if (num <= 0.01f)
			{
				SetSpreadNoneImgState(NoneSpreadActive.Active);
			}
			else
			{
				SetSpreadNoneImgState(NoneSpreadActive.Disactive);
			}
		}
	}

	private void SetSpreadNoneImgState(NoneSpreadActive eactive)
	{
		if (cacheActive == eactive)
		{
			return;
		}
		bool flag = eactive == NoneSpreadActive.Active;
		foreach (SpreadNoneImg item in config.NoneSpread)
		{
			item.ActiveImg.alpha = (flag ? 1 : 0);
			item.normalImg.alpha = ((!flag) ? 1 : 0);
		}
		foreach (CanvasGroup item2 in config.HideOnNoneSpread)
		{
			item2.alpha = ((!flag) ? 1 : 0);
		}
	}

	private void SetSpreadRotate(float percent)
	{
		foreach (SpreadRotateInfo rotateInfo in config.RotateInfos)
		{
			float z = Mathf.Lerp(rotateInfo.RotateMin, rotateInfo.RotateMax, percent);
			rotateInfo.rotateCenter.localEulerAngles = new Vector3(0f, 0f, z);
		}
	}

	public void Dispose()
	{
		targetValue = 0f;
		percet = 0f;
		velocity = 0f;
	}

	public void Reset()
	{
	}
}
