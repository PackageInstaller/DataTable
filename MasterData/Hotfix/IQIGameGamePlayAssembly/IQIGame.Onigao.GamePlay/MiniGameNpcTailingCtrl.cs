using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using IQIGame.Onigao.GamePlay.NpcTailingCtrl;
using IQIGame.Onigao.GamePlay.Param;
using NetProtocol.Enum;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class MiniGameNpcTailingCtrl : CoreGameplayDependentMiniGame
{
	private ResLoader _resLoader;

	private NpcTailingController _npcTailingController;

	private GameObject _tailingObj;

	private MiniGameType _currentType;

	protected override void OnModuleGameplayInit()
	{
		MsgDispatcher.AddListener<MiniGameType, int>(MsgEventType.StartMiniGame, OnStartMiniGame);
		MsgDispatcher.AddListener<bool>(MsgEventType.TailingGameExit, ExitTailing);
	}

	protected override void OnSceneLoaded()
	{
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
	}

	protected override void OnDispose()
	{
		MsgDispatcher.RemoveListener<MiniGameType, int>(MsgEventType.StartMiniGame, OnStartMiniGame);
		MsgDispatcher.RemoveListener<bool>(MsgEventType.TailingGameExit, ExitTailing);
	}

	private void OnStartMiniGame(MiniGameType type, int cid)
	{
		_currentType = type;
		if (type != MiniGameType.NpcTailing)
		{
			return;
		}
		if (TableCenter.levelPlayTailAfter.Get(cid).ShowPopup)
		{
			ManagerCenter.UI.ShowWindowSync<UITailingTips>(UD_TailingTips.Create(1, cid, () =>
			{
				StartTailing(cid).Forget();
			}));
		}
		else
		{
			StartTailing(cid).Forget();
		}
	}

	private async UniTaskVoid StartTailing(int cid)
	{
		await Enter(cid);
	}

	public void ExitTailing(bool isSuccess)
	{
		_npcTailingController.PlayViewEffect().Forget();
		if (isSuccess || _npcTailingController.exitPos == Vector3.zero)
		{
			Exit(playerAvatarEntity.unityPosOfData).Forget();
		}
		else
		{
			Exit(_npcTailingController.exitPos).Forget();
		}
	}

	protected override async UniTask PrepareGameplayScene(int cid)
	{
		if (_currentType != MiniGameType.NpcTailing)
		{
			return;
		}
		if (_resLoader == null)
		{
			_resLoader = ResLoader.Create();
		}
		CfgLevelPlayTailAfter cfgLevelPlayTailAfter = TableCenter.levelPlayTailAfter.Get(cid);
		if (cfgLevelPlayTailAfter != null)
		{
			GameObject go = await _resLoader.LoadABAssetAwait<GameObject>(cfgLevelPlayTailAfter.PredefinedPath_fullPath);
			if (_resLoader != null)
			{
				_tailingObj = go.Instantiate();
				_npcTailingController = AddSubController<NpcTailingController>();
				_npcTailingController.cid = cid;
			}
		}
	}

	protected override void OnExit()
	{
		if (_currentType == MiniGameType.NpcTailing)
		{
			TailingMono component = _tailingObj.GetComponent<TailingMono>();
			ManagerCenter.Audio.RemoveBgm(component.bgmAudioId);
			_npcTailingController.ExitGame();
			Object.Destroy(_tailingObj);
			_tailingObj = null;
			if (_resLoader != null)
			{
				ResLoader resLoader = _resLoader;
				_resLoader = null;
				resLoader.Put2Pool();
			}
		}
		_currentType = MiniGameType.None;
	}

	protected override void OnEnter()
	{
		if (_currentType == MiniGameType.NpcTailing)
		{
			TailingMono component = _tailingObj.GetComponent<TailingMono>();
			_ = component.bgmAudioId;
			ManagerCenter.Audio.PlayAudioById(NpcTailingConst.EnterAudioId);
			_npcTailingController.Init(component).Forget();
		}
	}

	protected override Transform GetPlayerAvatarHolder()
	{
		return null;
	}

	protected override void OnUpdateCheckMove()
	{
		_npcTailingController.CheckPlayerMove();
	}
}
