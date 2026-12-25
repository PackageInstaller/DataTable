using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ActorSignCareerCtrl : UIControllerBase
{
	private int m_charId;

	[AutoBind("./Icon", AutoBindAttribute.InitState.NotInit, true)]
	public ColorWeaknessComp m_weakComp;

	[AutoBind("./Icon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_signIcon;

	[AutoBind("./JobIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_careerIcon;

	[AutoBind("./LLRJobEffect", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_llrEffect;

	[AutoBind("./ShenEffect", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_godEffect;

	[AutoBind("./MoEffect", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_demonEffect;

	[AutoBind("./DarkState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_darkState;

	[AutoBind("./ShenMoUp", AutoBindAttribute.InitState.Inactive, false)]
	public CommonUIStateController m_shenmoUp;

	[AutoBind("./ShenMoDown", AutoBindAttribute.InitState.Inactive, false)]
	public CommonUIStateController m_shenmoDown;

	[AutoBind("./ShenMoUp/AniState", AutoBindAttribute.InitState.Inactive, false)]
	public CommonUIStateController m_shenmoUpAniState;

	[AutoBind("./ShenMoDown/AniState", AutoBindAttribute.InitState.Inactive, false)]
	public CommonUIStateController m_shenmoDownAniState;

	public static ActorSignCareerCtrl Get(Transform p1)
	{
		if (null == p1)
		{
			return null;
		}
		ActorSignCareerCtrl actorSignCareerCtrl = null;
		if (p1.childCount > 0)
		{
			actorSignCareerCtrl = p1.GetChild(0).GetComponent<ActorSignCareerCtrl>();
			if (null == actorSignCareerCtrl)
			{
				actorSignCareerCtrl = p1.GetComponentInChildren<ActorSignCareerCtrl>();
			}
		}
		if (null != actorSignCareerCtrl)
		{
			return actorSignCareerCtrl;
		}
		GameObject asset = AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefabNew_ABS/PropertyPrefab.prefab");
		if (null == asset)
		{
			return null;
		}
		Transform transform = GameObjectUtility.CloneGameObject(asset, p1).transform;
		transform.localScale = Vector3.one;
		RectTransform obj = transform as RectTransform;
		obj.pivot = new Vector2(0.5f, 0.5f);
		obj.anchorMin = Vector2.zero;
		obj.anchorMax = Vector2.one;
		obj.offsetMin = Vector2.zero;
		obj.offsetMax = Vector2.zero;
		return GameObjectUtility.AddControllerToGameObject<ActorSignCareerCtrl>(transform.gameObject);
	}

	public static void SetInfo(BattleActorInfo p1, Transform p2)
	{
		ActorSignCareerCtrl actorSignCareerCtrl = Get(p2);
		if (!(null == actorSignCareerCtrl) && p1 != null)
		{
			actorSignCareerCtrl.UpdateInfo(p1.ActorSign, p1.CareerType, p1.BattleActor._0024IJC());
			actorSignCareerCtrl.UpdateGodDemonSlotAddInfo(p1.ActorSign, GodDemonUIUtil.GetAttackSlotAddSign(p1.BattleActor), GodDemonUIUtil.GetDefenseSlotAddSign(p1.BattleActor));
		}
	}

	public static void SetInfo(BattleActorChar p1, Transform p2)
	{
		ActorSignCareerCtrl actorSignCareerCtrl = Get(p2);
		if (!(null == actorSignCareerCtrl) && p1 != null)
		{
			actorSignCareerCtrl.UpdateInfo(p1._0024XgC(), p1._0024ZgC(), p1._0024IJC());
			actorSignCareerCtrl.UpdateGodDemonSlotAddInfo(p1._0024XgC(), GodDemonUIUtil.GetAttackSlotAddSign(p1), GodDemonUIUtil.GetDefenseSlotAddSign(p1));
		}
	}

	public static void SetInfo(int p1, Transform p2)
	{
		ActorSignCareerCtrl actorSignCareerCtrl = Get(p2);
		if (!(null == actorSignCareerCtrl))
		{
			actorSignCareerCtrl.UpdateInfo(p1);
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(p1);
			if (configDataCharacterInfo != null)
			{
				actorSignCareerCtrl.UpdateGodDemonSlotAddInfo(configDataCharacterInfo.ActorSign, ActorSign.ActorSign_Unknow, ActorSign.ActorSign_Unknow);
			}
		}
	}

	public static ActorSignCareerCtrl SetInfo(StaticActor p1, Transform p2)
	{
		if (p1 == null)
		{
			return null;
		}
		ActorSignCareerCtrl actorSignCareerCtrl = Get(p2);
		if (null == actorSignCareerCtrl)
		{
			return null;
		}
		actorSignCareerCtrl.UpdateInfo(p1._0024IJC());
		actorSignCareerCtrl.UpdateGodDemonSlotAddInfo(p1._0024XgC(), GodDemonUIUtil.GetAttackSlotAddSign(p1), GodDemonUIUtil.GetDefenseSlotAddSign(p1));
		return actorSignCareerCtrl;
	}

	public static void SetInfo(CharInstanceInfo p1, Transform p2)
	{
		ActorSignCareerCtrl actorSignCareerCtrl = Get(p2);
		if (!(null == actorSignCareerCtrl))
		{
			actorSignCareerCtrl.UpdateInfo(p1.m_charId);
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(p1.m_charId);
			if (configDataCharacterInfo != null)
			{
				actorSignCareerCtrl.UpdateGodDemonSlotAddInfo(configDataCharacterInfo.ActorSign, GodDemonUIUtil.GetAttackSlotAddSign(p1), GodDemonUIUtil.GetDefenseSlotAddSign(p1));
			}
		}
	}

	public static void SetInfo(CharSimpleInfo p1, Transform p2)
	{
		if (p1 == null)
		{
			return;
		}
		ActorSignCareerCtrl actorSignCareerCtrl = Get(p2);
		if (!(null == actorSignCareerCtrl))
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(p1.CharId);
			if (configDataCharacterInfo != null)
			{
				actorSignCareerCtrl.UpdateInfo(p1.CharId);
				actorSignCareerCtrl.UpdateGodDemonSlotAddInfo(configDataCharacterInfo.ActorSign, GodDemonUIUtil.GetAttackSlotAddSign(p1), GodDemonUIUtil.GetDefenseSlotAddSign(p1));
			}
		}
	}

	public void SetDark(bool p1)
	{
		m_darkState.SetToUIStateExtra(p1 ? "Dark" : "Normal");
		m_llrEffect.SetActiveSafely(!p1 && CharacterUtil.IsURLCollectionChr(m_charId));
	}

	private void UpdateInfo(ActorSign p1, CareerType p2, int p3 = 0, bool p4 = false)
	{
		m_signIcon.sprite = AssetUtility.GetSprite(CommonUtility.GetPropertyPath(p1, p3));
		if (m_weakComp != null)
		{
			m_weakComp.ChangeSprite();
		}
		m_careerIcon.sprite = AssetUtility.GetSprite(CommonUtility.GetCareerPath(p2, p4));
		m_llrEffect.SetActiveSafely(CharacterUtil.IsURLCollectionChr(p3));
		m_godEffect.SetActiveSafely(p1 == ActorSign.ActorSign_God);
		m_demonEffect.SetActiveSafely(p1 == ActorSign.ActorSign_Demon);
		m_charId = p3;
	}

	private void UpdateInfo(int p1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(p1);
		if (configDataCharacterInfo != null)
		{
			UpdateInfo(configDataCharacterInfo.ActorSign, configDataCharacterInfo.Career, p1);
		}
	}

	private void UpdateGodDemonSlotAddInfo(ActorSign p1, ActorSign p2, ActorSign p3)
	{
		bool flag = GodDemonUIUtil.IsGodDemon(p1);
		bool flag2 = flag && p2 != ActorSign.ActorSign_Unknow;
		bool flag3 = flag && p3 != ActorSign.ActorSign_Unknow;
		m_shenmoUp.SetActiveSafely(flag2);
		if (flag2)
		{
			m_shenmoUp.SetToUIStateExtra(GetStateName(p2));
		}
		m_shenmoDown.SetActiveSafely(flag3);
		if (flag3)
		{
			m_shenmoDown.SetToUIStateExtra(GetStateName(p3));
		}
	}

	private string GetStateName(ActorSign p1)
	{
		return p1 switch
		{
			ActorSign.ActorSign_Fire => "Yan", 
			ActorSign.ActorSign_Dusk => "You", 
			ActorSign.ActorSign_Electricity => "Lei", 
			ActorSign.ActorSign_Ice => "Bing", 
			ActorSign.ActorSign_Light => "Guang", 
			ActorSign.ActorSign_Shadow => "An", 
			_ => string.Empty, 
		};
	}
}
