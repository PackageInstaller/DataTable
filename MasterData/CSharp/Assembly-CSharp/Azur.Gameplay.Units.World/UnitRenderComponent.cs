using System;
using Azur.Gameplay.World;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Units.World;

public class UnitRenderComponent : AzurUnitComponent, IWorldUnitViewLifeCycle
{
	private Action m_dissolveDoneCb;

	private Action m_fadeDoneCb;

	public WorldUnit Target => m_Target as WorldUnit;

	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
	}

	public void StartDissolve(float dissolveTime, bool isShow, Action doneCb)
	{
		m_dissolveDoneCb = doneCb;
		IWorldInstance instance = Target.GetInstance<IWorldInstance>();
		if (instance != null)
		{
			DissolveArgs dissolveArgs = ClassManager.Get<DissolveArgs>();
			dissolveArgs.isShow = isShow;
			dissolveArgs.dissolveTime = dissolveTime;
			dissolveArgs.endCallback = DissolveDone;
			if (instance is VATInstance vATInstance)
			{
				vATInstance.StartDissolve(dissolveArgs);
			}
			else if (instance is NpcEntity npcEntity)
			{
				npcEntity.BindHandle.entity.Transmit(ETransmitType.DyingDissolve, dissolveArgs);
			}
			dissolveArgs.Free();
			if (dissolveTime != 0f)
			{
				StartBlockInstanceSwitch();
			}
		}
	}

	public void StartFade(float time, bool isShow, Action doneCb)
	{
		m_fadeDoneCb = doneCb;
		IWorldInstance instance = Target.GetInstance<IWorldInstance>();
		if (instance != null)
		{
			GraduallyFadeArgs graduallyFadeArgs = ClassManager.Get<GraduallyFadeArgs>();
			graduallyFadeArgs.visible = isShow;
			graduallyFadeArgs.duration = time;
			graduallyFadeArgs.endCallback = FadeDone;
			if (instance is VATInstance vATInstance)
			{
				vATInstance.StartFade(graduallyFadeArgs);
			}
			else if (instance is NpcEntity npcEntity)
			{
				npcEntity.Transmit(ETransmitType.GraduallyFade, graduallyFadeArgs);
			}
			ClassManager.Free(graduallyFadeArgs);
			if (time != 0f)
			{
				StartBlockInstanceSwitch();
			}
		}
	}

	public void SetFade(float val)
	{
		IWorldInstance instance = Target.GetInstance<IWorldInstance>();
		if (instance == null)
		{
			return;
		}
		if (instance is VATInstance vATInstance)
		{
			vATInstance.SetFade(val);
		}
		else if (instance is NpcEntity npcEntity)
		{
			using ChangeEntityFadeArgs changeEntityFadeArgs = ClassManager.Get<ChangeEntityFadeArgs>();
			changeEntityFadeArgs.fadeValue = val;
			npcEntity.BindHandle.entity.Transmit(ETransmitType.ChangeEntityFade, changeEntityFadeArgs);
		}
		StartBlockInstanceSwitch();
	}

	private void DissolveDone()
	{
		StopBlockInstanceSwitch();
		m_dissolveDoneCb?.Invoke();
	}

	private void FadeDone()
	{
		StopBlockInstanceSwitch();
		m_fadeDoneCb?.Invoke();
	}

	private void StartBlockInstanceSwitch()
	{
		if (m_Target is WorldNpc worldNpc)
		{
			worldNpc.AddBlockSource(EVATNPCSwitchBlockSource.RenderPerforming);
		}
	}

	private void StopBlockInstanceSwitch()
	{
		if (m_Target is WorldNpc worldNpc)
		{
			worldNpc.RemoveBlockSource(EVATNPCSwitchBlockSource.RenderPerforming);
		}
	}

	public void OnPreWorldUnitViewCreate()
	{
	}

	public void OnPostWorldUnitViewCreate()
	{
	}

	public void OnPreWorldUnitViewDestroy()
	{
	}

	public void OnPostWorldUnitViewDestroy()
	{
		StopBlockInstanceSwitch();
	}
}
