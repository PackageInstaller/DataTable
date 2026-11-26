using System;
using System.Globalization;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Framework.Extension;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class GiveGiftScene : UISceneModule
{
	private int m_charactorId = -1;

	private int m_unitId;

	public GameObject charaGo;

	private LuaTable m_entity;

	private LuaTable m_ikComp;

	private Action<bool> m_onModelLoadWaitOverCallback;

	public int CharactorId => m_charactorId;

	public int UnitId => m_unitId;

	public void SetData(int charactorId)
	{
		m_charactorId = charactorId;
		m_unitId = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(AzurWorld.heroMgr.GetUsingClothingId(0uL, m_charactorId)).unitId;
	}

	public void SetOnModelLoadWaitOverCallback(Action<bool> callback)
	{
		m_onModelLoadWaitOverCallback = callback;
	}

	private static Vector3[] ParseVectors(string s)
	{
		string[] array = s.Split('|');
		Vector3[] array2 = new Vector3[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			string[] array3 = array[i].Split('#');
			array2[i] = new Vector3(float.Parse(array3[0], CultureInfo.InvariantCulture), float.Parse(array3[1], CultureInfo.InvariantCulture), float.Parse(array3[2], CultureInfo.InvariantCulture));
		}
		return array2;
	}

	public override void Created()
	{
		cameraRoot.ActiveTrans(isActive: true);
		Vector3[] array = ParseVectors(TDBaseTable<TDHeroTable, TDHero, int>.GetData(m_charactorId).giftInfo);
		cameraRoot.transform.localPosition = array[0];
		cameraRoot.transform.rotation = Quaternion.Euler(array[1]);
		cameraRoot.transform.localScale = array[2];
		LoadCharactor().Forget();
	}

	private async UniTask LoadCharactor()
	{
		string modelPath = TDUnitTable.GetModelPath(m_unitId, 1);
		await loader.LoadAsync(modelPath, modelRoot, (uint instanceId, GameObject go) =>
		{
			if (!(go == null))
			{
				BiologyAvatar biologyAvatar = GameUtil.GetModComponent(typeof(BiologyAvatar), go) as BiologyAvatar;
				if (biologyAvatar != null)
				{
					biologyAvatar.isSync = true;
				}
				SetIK(go);
			}
		}, defaulActive: true, AssetLoadPriority.GetPriority("UI_Page_NonConfig"));
	}

	public void SetIK(GameObject charaGo)
	{
		if (!charaGo)
		{
			return;
		}
		charaGo.AddComponent<UISceneModelTool>().SetCharacterBounds();
		charaGo.transform.localPosition = new Vector3(0f, 0f, 0f);
		m_entity = UIManager.luaMiddleware.CreatePreviewNpcEntity(m_unitId, charaGo, null, EUIEntityEntranceType.Gift);
		if (m_charactorId != 108003)
		{
			GameObject gameObject = modelRoot.parent.Find("ikPoint")?.gameObject;
			if (gameObject == null)
			{
				gameObject = new GameObject("ikPoint");
				string text = TDBaseTable<TDHeroTable, TDHero, int>.GetData(m_charactorId).giftLookat;
				if (string.IsNullOrEmpty(text))
				{
					text = TDBaseTable<TDHeroTable, TDHero, int>.GetData(m_charactorId).giftInfo;
				}
				Vector3[] array = ParseVectors(text);
				gameObject.transform.SetParent(modelRoot.parent);
				gameObject.transform.localPosition = array[0];
				gameObject.transform.localRotation = Quaternion.Euler(array[1]);
				gameObject.transform.localScale = array[2];
			}
			LuaFunction luaFunction = m_entity.Get<LuaFunction>("getIkComponent");
			m_ikComp = luaFunction.Func<LuaTable, bool, LuaTable>(m_entity, a2: true);
			m_ikComp.Get<LuaFunction>("setIKDistance").Action(m_ikComp, 20f);
			m_ikComp.Get<LuaFunction>("enableIKImmediately").Action(m_ikComp, gameObject.transform);
		}
		m_entity.Get<LuaFunction>("play").Action(m_entity, TDBaseTable<TDHeroTable, TDHero, int>.GetData(m_charactorId).giftAction);
		m_onModelLoadWaitOverCallback?.Invoke(obj: true);
	}

	public void ReplayEntranceAnim()
	{
		if (m_entity != null)
		{
			PlayableAnimator playableAnimator = m_entity.Get<PlayableAnimator>("playableAnimator");
			if (!(playableAnimator == null))
			{
				playableAnimator.Play(TDBaseTable<TDHeroTable, TDHero, int>.GetData(m_charactorId).giftAction, -1, 0f);
			}
		}
	}

	public override void Destroy()
	{
		if (m_entity != null)
		{
			m_entity.Get<LuaFunction>("clearAnim")?.Action(m_entity);
		}
		if (m_ikComp != null)
		{
			m_ikComp.Get<LuaFunction>("disableIK").Action(m_ikComp);
		}
		if ((bool)charaGo)
		{
			UnityEngine.Object.Destroy(charaGo);
			charaGo = null;
		}
		base.Destroy();
	}
}
