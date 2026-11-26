using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Extensions;
using Azur.Gameplay.Core.Extension;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Gameplay.UI;

namespace Assets.Scripts.Gameplay.UI.Page.TeamMatch.Material;

public class NestTeamSceneProxy
{
	public class LoadInfo
	{
		public int Slot;

		public int HeroCid;

		public int PlayerId;

		public int ClothingId;

		public bool IsDelete;

		public bool IsLoading;

		public bool IsEqual(int slot, int playerId, int heroCid, int clothingId)
		{
			if (slot == Slot && playerId == PlayerId && heroCid == HeroCid && clothingId == ClothingId)
			{
				return true;
			}
			return false;
		}
	}

	public const string ScenePrefabPath = "Program/UIScene/pre_nestScene_ui_01.prefab";

	public List<LoadInfo> m_loadingList = new List<LoadInfo>();

	public Dictionary<int, LoadInfo> m_loadedDic = new Dictionary<int, LoadInfo>();

	private NestTeamScene uiScene;

	private Action m_initedCall;

	private bool m_sceneLoaded;

	private TimerComponent m_TimerComponent;

	public NestTeamSceneProxy(UIModule main)
	{
		uiScene = main.AddModule<NestTeamScene>(main);
		m_TimerComponent = main.AddComponent<TimerComponent>();
	}

	public void Start(Action initedCall = null)
	{
		uiScene.OnShow();
		m_initedCall = initedCall;
		InitScene();
	}

	private void InitScene()
	{
		m_sceneLoaded = false;
		string path = "Program/UIScene/pre_nestScene_ui_01.prefab";
		uiScene.Generate(path).ToSyncAction(onModelLoadWaitOver);
	}

	private void onModelLoadWaitOver(bool result = true)
	{
		m_sceneLoaded = true;
		LoadPosCharacter().Forget();
	}

	public void Load(int slot, int playerId, int heroCid, int clothingId, bool forceReload = false)
	{
		if (m_loadedDic.TryGetValue(slot, out var value))
		{
			if (!forceReload && value.IsEqual(slot, playerId, heroCid, clothingId))
			{
				return;
			}
			DestroyCharcractor(slot);
		}
		value = m_loadingList.Find((LoadInfo a) => a.Slot == slot);
		if (value != null)
		{
			if (forceReload || !value.IsEqual(slot, playerId, heroCid, clothingId))
			{
				if (!value.IsLoading)
				{
					value.Slot = slot;
					value.PlayerId = playerId;
					value.HeroCid = heroCid;
					value.ClothingId = clothingId;
				}
				else
				{
					value.IsDelete = true;
				}
			}
			else
			{
				value.IsDelete = false;
			}
		}
		if (value == null || value.IsDelete)
		{
			m_loadingList.Add(new LoadInfo
			{
				Slot = slot,
				PlayerId = playerId,
				HeroCid = heroCid,
				ClothingId = clothingId
			});
		}
		LoadPosCharacter().Forget();
	}

	private async UniTask LoadPosCharacter()
	{
		if (!m_sceneLoaded)
		{
			return;
		}
		if (m_loadingList.Count == 0)
		{
			Action initedCall = m_initedCall;
			m_initedCall = null;
			if (uiScene != null)
			{
				uiScene.UpdateCamerasActiveState(isActive: true);
			}
			initedCall?.Invoke();
		}
		else if (!m_loadingList.get_Item(0).IsLoading)
		{
			LoadInfo loadInfo = m_loadingList.get_Item(0);
			loadInfo.IsLoading = true;
			uiScene.SetData(loadInfo.Slot, loadInfo.HeroCid, loadInfo.PlayerId, loadInfo.ClothingId);
			await uiScene.LoadPosCharacter(loadInfo.Slot, OnPosCharacterLoaded, m_TimerComponent);
		}
	}

	public void ShowCharacter(int slot)
	{
		uiScene.SwitchCharacter(slot);
	}

	public void DestroyCharcractor(int slot)
	{
		LoadInfo loadInfo = m_loadingList.Find((LoadInfo a) => a.Slot == slot);
		if (loadInfo != null)
		{
			loadInfo.IsDelete = true;
		}
		if (m_loadedDic.TryRemove(slot))
		{
			uiScene.destroyPosCharacter(slot);
		}
	}

	private void OnPosCharacterLoaded(int pos)
	{
		LoadInfo loadInfo = m_loadingList.get_Item(0);
		m_loadedDic.set_Item(loadInfo.Slot, loadInfo);
		if (loadInfo.IsDelete)
		{
			DestroyCharcractor(loadInfo.Slot);
		}
		else
		{
			ShowCharacter(loadInfo.Slot);
		}
		m_loadingList.RemoveAt(0);
		LoadPosCharacter().Forget();
	}

	public void Destroy()
	{
		m_sceneLoaded = false;
		int[] array = m_loadedDic.Keys.ToArray();
		foreach (int slot in array)
		{
			DestroyCharcractor(slot);
		}
		m_loadedDic.Clear();
		m_loadingList.Clear();
		uiScene.Destroy();
	}

	public void Hide()
	{
		uiScene.OnHide();
	}
}
