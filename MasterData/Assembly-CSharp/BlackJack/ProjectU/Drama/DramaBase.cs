using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Drama;

public class DramaBase
{
	[Serializable]
	public enum E_DramaType
	{
		E_TimeDelay,
		E_TimeScale,
		E_CameraFade,
		E_CameraShake,
		E_SceneOverlay,
		E_PlayEfx,
		E_PlaySound,
		E_OnHit,
		E_PlayAnimation,
		E_CallFunction,
		E_PlayAnimationWrap,
		E_DramaChain,
		E_DramaBreak,
		E_DramaParallel,
		E_CameraRadialBlur,
		E_DramaPhantom,
		E_DramaWeaponAnimation,
		E_DramaStopDrama,
		E_DramaPlayUnityTimeline,
		E_DramaSpawnProjectile,
		E_DramaSwitchBloodBar,
		E_DramaSwitchCharacter,
		E_DramaSkillPullScreen,
		E_DramaPlayMorphAnimation,
		E_DramaCharacterChangeMaterial,
		E_SceneOverlayOpen,
		E_SceneOverlayClose,
		E_FadeIn,
		E_FadeOut,
		E_DramaCallDramaTimelineEndCallback,
		E_DramaFrameStop,
		E_DramaScreenColorReverse,
		E_DramaChangeActorState,
		E_DramaPassiveMove,
		E_DramaCameraFocusGrid,
		E_DramaTeleport,
		E_DramaLookAtNearActor,
		E_DramaActorAttachStart,
		E_DramaActorAttachEnd,
		E_DramaMoveTimelineObjPos,
		E_DramaLockOrUnlockTouch,
		E_DramaLookAtTarget,
		E_DramaTeleportAttachActor,
		E_HideGameObject,
		E_ShowGameObject,
		E_DramaPlaySpineState,
		E_DramaPlayDialogue,
		E_DramaBroadcastDramaEvent,
		E_DramaPlayAnimationOutBattle,
		E_DramaPlayEfxOutBattle,
		E_DramaFadeOutBattle,
		E_HideSceneGameObject,
		E_Illegal
	}

	public enum E_PlayMode
	{
		E_ONCE,
		E_LOOP,
		E_LOOPCOUNT
	}

	protected enum E_State
	{
		E_STATE_INIT,
		E_STATE_START,
		E_STATE_PLAYING,
		E_STATE_END
	}

	protected bool mbKeepLoop;

	public bool isMute;

	private E_PlayMode mePlayMode;

	private E_State meState;

	private int miLoopCount;

	private int miCurrentLoopCount;

	protected bool mbCheckEnd;

	public float miStartFrame;

	private Dictionary<string, object> mDramaCtx = new Dictionary<string, object>();

	public string diagnosticState => meState.ToString();

	public DramaSequence Seq { get; set; }

	public string Tag { get; set; }

	public static DramaBase CreateDrama(E_DramaType _1)
	{
		DramaBase dramaBase = null;
		return _1 switch
		{
			E_DramaType.E_TimeDelay => (DramaBase)new DramaDelayTime(), 
			E_DramaType.E_TimeScale => new DramaScaleTime(), 
			E_DramaType.E_CameraFade => new DramaCameraFade(), 
			E_DramaType.E_CameraShake => new DramaCameraShake(), 
			E_DramaType.E_CameraRadialBlur => new DramaCameraRadialBlur(), 
			E_DramaType.E_SceneOverlay => new DramaSceneOverlay(), 
			E_DramaType.E_SceneOverlayOpen => new DramaSceneOverlayOpen(), 
			E_DramaType.E_SceneOverlayClose => new DramaSceneOverlayClose(), 
			E_DramaType.E_PlayEfx => new DramaPlayEfx(), 
			E_DramaType.E_DramaChangeActorState => new DramaChangeActorState(), 
			E_DramaType.E_DramaPassiveMove => new DramaPassiveMove(), 
			E_DramaType.E_OnHit => new DramaOnHit(), 
			E_DramaType.E_PlayAnimation => new DramaPlayAnimation(), 
			E_DramaType.E_DramaPlayMorphAnimation => new DramaPlayMorphAnimation(), 
			E_DramaType.E_CallFunction => new DramaCallFunction(), 
			E_DramaType.E_PlayAnimationWrap => new DramaPlayAnimationWrap(), 
			E_DramaType.E_DramaChain => new DramaChain(), 
			E_DramaType.E_DramaBreak => new DramaBreak(), 
			E_DramaType.E_DramaParallel => new DramaParallel(), 
			E_DramaType.E_DramaPhantom => new DramaPlayPhantom(), 
			E_DramaType.E_DramaWeaponAnimation => new DramaWeaponAnimation(), 
			E_DramaType.E_DramaStopDrama => new DramaStopDrama(), 
			E_DramaType.E_DramaCallDramaTimelineEndCallback => new DramaCallDramaTimeLineEndCallback(), 
			E_DramaType.E_DramaPlayUnityTimeline => new DramaPlayUnityTimeline(), 
			E_DramaType.E_DramaSpawnProjectile => new DramaSpawnProjectile(), 
			E_DramaType.E_DramaSwitchBloodBar => new DramaSwitchBloodBar(), 
			E_DramaType.E_DramaSwitchCharacter => new DramaSwitchCharacter(), 
			E_DramaType.E_DramaSkillPullScreen => new DramaSkillPullScreen(), 
			E_DramaType.E_DramaCharacterChangeMaterial => new DramaCharacterChangeMaterial(), 
			E_DramaType.E_FadeIn => new DramaFadeIn(), 
			E_DramaType.E_FadeOut => new DramaFadeOut(), 
			E_DramaType.E_DramaFrameStop => new DramaFrameStop(), 
			E_DramaType.E_DramaScreenColorReverse => new DramaScreenColorReverse(), 
			E_DramaType.E_DramaCameraFocusGrid => new DramaCameraFocusGrid(), 
			E_DramaType.E_DramaMoveTimelineObjPos => new DramaMoveTimelineObjPos(), 
			E_DramaType.E_DramaLockOrUnlockTouch => new DramaLockOrUnlockTouch(), 
			E_DramaType.E_DramaTeleport => new DramaTeleport(), 
			E_DramaType.E_DramaLookAtNearActor => new DramaLookAtNearActor(), 
			E_DramaType.E_DramaActorAttachStart => new DramaActorAttachStart(), 
			E_DramaType.E_DramaActorAttachEnd => new DramaActorAttachEnd(), 
			E_DramaType.E_DramaTeleportAttachActor => new DramaTeleportAttachActor(), 
			E_DramaType.E_DramaLookAtTarget => new DramaLookAtTarget(), 
			E_DramaType.E_HideGameObject => new DramaHideGameObject(), 
			E_DramaType.E_ShowGameObject => new DramaShowGameObject(), 
			E_DramaType.E_DramaPlaySpineState => new DramaPlaySpineState(), 
			E_DramaType.E_DramaPlayDialogue => new DramaPlayDialogue(), 
			E_DramaType.E_DramaBroadcastDramaEvent => new DramaBroadcastDramaEvent(), 
			E_DramaType.E_PlaySound => new DramaPlaySound(), 
			E_DramaType.E_DramaPlayAnimationOutBattle => new DramaPlayAnimationOutBattle(), 
			E_DramaType.E_DramaPlayEfxOutBattle => new DramaPlayEfxOutBattle(), 
			E_DramaType.E_DramaFadeOutBattle => new DramaFadeOutBattle(), 
			E_DramaType.E_HideSceneGameObject => new DramaHideSceneGameObject(), 
			_ => null, 
		};
	}

	public T GetNextDramaInTimeline<T>() where T : DramaBase
	{
		BattleObjectPool.BattleObjectPoolHandle battleObjectPoolHandle = Singleton<BattleObjectPool>.Instance.FetchWithHandle<List<T>>();
		try
		{
			List<T>  = battleObjectPoolHandle.m_data as List<T>;
			Seq.Timeline.FindDramas(ref );
			float num = miStartFrame;
			T val = null;
			foreach (T item in )
			{
				if (!(item.miStartFrame <= num) && (val == null || !(val.miStartFrame < item.miStartFrame)) && (val == null || val.Seq != item.Seq))
				{
					val = item;
				}
			}
			return val;
		}
		finally
		{
			((IDisposable)battleObjectPoolHandle/*cast due to constrained. prefix*/).Dispose();
		}
	}

	public void Play(E_PlayMode _1 = E_PlayMode.E_ONCE, int _1 = 0)
	{
		if (meState != E_State.E_STATE_INIT)
		{
			return;
		}
		if (isMute)
		{
			meState = E_State.E_STATE_END;
			return;
		}
		mePlayMode = _1;
		if (mePlayMode == E_PlayMode.E_LOOPCOUNT)
		{
			miLoopCount = _1;
			miCurrentLoopCount = 0;
		}
		OnStart();
		meState = E_State.E_STATE_PLAYING;
	}

	public bool IsDramaEnd()
	{
		return meState == E_State.E_STATE_END;
	}

	public virtual void ReStart()
	{
		meState = E_State.E_STATE_INIT;
		mbCheckEnd = false;
	}

	public virtual bool TryGet(string _1, ref bool _1)
	{
		switch (_1)
		{
		case "mute":
			_1 = isMute;
			return true;
		case "loop":
			_1 = mbKeepLoop;
			return true;
		default:
			return false;
		}
	}

	public virtual bool TryGet(string _1, ref int _1)
	{
		return false;
	}

	public virtual bool TryGet(string _1, ref float _1)
	{
		return false;
	}

	public virtual void Set(string _1, bool _1)
	{
		switch (_1)
		{
		case "mute":
			isMute = _1;
			break;
		case "loop":
			mbKeepLoop = _1;
			break;
		}
	}

	public virtual void Set(string _1, int _1)
	{
	}

	public virtual void Set(string _1, float _1)
	{
	}

	public virtual bool ParseData()
	{
		return true;
	}

	public virtual void Tick(float _1)
	{
		switch (meState)
		{
		case E_State.E_STATE_START:
			OnStart();
			meState = E_State.E_STATE_PLAYING;
			break;
		case E_State.E_STATE_PLAYING:
			OnTick(_1);
			if (!IsEnd())
			{
				break;
			}
			if (mePlayMode == E_PlayMode.E_ONCE)
			{
				OnEnd();
				meState = E_State.E_STATE_END;
			}
			else if (mePlayMode == E_PlayMode.E_LOOP)
			{
				Reset();
				meState = E_State.E_STATE_START;
			}
			else if (mePlayMode == E_PlayMode.E_LOOPCOUNT)
			{
				miCurrentLoopCount++;
				if (miCurrentLoopCount >= miLoopCount)
				{
					OnEnd();
					meState = E_State.E_STATE_END;
				}
				else
				{
					Reset();
					meState = E_State.E_STATE_START;
				}
			}
			break;
		case E_State.E_STATE_INIT:
		case E_State.E_STATE_END:
			break;
		}
	}

	protected virtual void OnTick(float _1)
	{
	}

	public virtual void Stop()
	{
		mbCheckEnd = true;
	}

	public virtual void Release()
	{
	}

	public void SetPlayCounts(int _1)
	{
		miLoopCount = _1;
	}

	public virtual bool SetDataFromActionProcess(ActionProcess _1)
	{
		return true;
	}

	public static int SortByStartFrame(DramaBase _1, DramaBase _1)
	{
		return _1.miStartFrame.CompareTo(_1.miStartFrame);
	}

	public bool TryGet<T>(string _1, ref T _1)
	{
		if (mDramaCtx.TryGetValue(_1, out var value))
		{
			_1 = (T)value;
			return true;
		}
		if (typeof(T).IsEnum)
		{
			int _2 = 0;
			bool flag = TryGet(_1, ref _2);
			if (flag)
			{
				_1 = (T)Enum.ToObject(typeof(T), _2);
			}
			return flag;
		}
		return false;
	}

	public void Set<T>(string _1, T _1)
	{
		if (mDramaCtx.ContainsKey(_1))
		{
			mDramaCtx.set_Item(_1, (object)_1);
		}
		else
		{
			mDramaCtx.Add(_1, _1);
		}
	}

	public Dictionary<string, object> GetCtx()
	{
		return mDramaCtx;
	}

	protected virtual void OnStart()
	{
	}

	protected virtual void OnEnd()
	{
	}

	protected virtual bool IsEnd()
	{
		if (mbCheckEnd)
		{
			return !mbKeepLoop;
		}
		return false;
	}

	protected void Reset()
	{
		mbCheckEnd = false;
	}

	public void SetEndState()
	{
		mbCheckEnd = false;
	}
}
