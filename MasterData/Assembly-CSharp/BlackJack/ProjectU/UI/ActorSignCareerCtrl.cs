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

	public static ActorSignCareerCtrl Get(Transform _1)
	{
		if (null == _1)
		{
			return null;
		}
		ActorSignCareerCtrl actorSignCareerCtrl = null;
		if (_1.childCount > 0)
		{
			actorSignCareerCtrl = _1.GetChild(0).GetComponent<ActorSignCareerCtrl>();
			if (null == actorSignCareerCtrl)
			{
				actorSignCareerCtrl = _1.GetComponentInChildren<ActorSignCareerCtrl>();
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
		Transform transform = GameObjectUtility.CloneGameObject(asset, _1).transform;
		transform.localScale = Vector3.one;
		RectTransform obj = transform as RectTransform;
		obj.pivot = new Vector2(0.5f, 0.5f);
		obj.anchorMin = Vector2.zero;
		obj.anchorMax = Vector2.one;
		obj.offsetMin = Vector2.zero;
		obj.offsetMax = Vector2.zero;
		return GameObjectUtility.AddControllerToGameObject<ActorSignCareerCtrl>(transform.gameObject);
	}

	public static void SetInfo(BattleActorInfo _1, Transform _1)
	{
		ActorSignCareerCtrl actorSignCareerCtrl = Get(_1);
		if (!(null == actorSignCareerCtrl) && _1 != null)
		{
			actorSignCareerCtrl.UpdateInfo(_1.ActorSign, _1.CareerType, _1.BattleActor._0024QeC());
			actorSignCareerCtrl.UpdateGodDemonSlotAddInfo(_1.ActorSign, GodDemonUIUtil.GetAttackSlotAddSign(_1.BattleActor), GodDemonUIUtil.GetDefenseSlotAddSign(_1.BattleActor));
		}
	}

	public static void SetInfo(BattleActorChar _1, Transform _1)
	{
		ActorSignCareerCtrl actorSignCareerCtrl = Get(_1);
		if (!(null == actorSignCareerCtrl) && _1 != null)
		{
			actorSignCareerCtrl.UpdateInfo(_1._0024gbC(), _1._0024ibC(), _1._0024QeC());
			actorSignCareerCtrl.UpdateGodDemonSlotAddInfo(_1._0024gbC(), GodDemonUIUtil.GetAttackSlotAddSign(_1), GodDemonUIUtil.GetDefenseSlotAddSign(_1));
		}
	}

	public static void SetInfo(int _1, Transform _1)
	{
		ActorSignCareerCtrl actorSignCareerCtrl = Get(_1);
		if (!(null == actorSignCareerCtrl))
		{
			actorSignCareerCtrl.UpdateInfo(_1);
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(_1);
			if (configDataCharacterInfo != null)
			{
				actorSignCareerCtrl.UpdateGodDemonSlotAddInfo(configDataCharacterInfo.ActorSign, ActorSign.ActorSign_Unknow, ActorSign.ActorSign_Unknow);
			}
		}
	}

	public static ActorSignCareerCtrl SetInfo(StaticActor _1, Transform _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ActorSignCareerCtrl actorSignCareerCtrl = Get(_1);
		if (null == actorSignCareerCtrl)
		{
			return null;
		}
		actorSignCareerCtrl.UpdateInfo(_1._0024QeC());
		actorSignCareerCtrl.UpdateGodDemonSlotAddInfo(_1._0024gbC(), GodDemonUIUtil.GetAttackSlotAddSign(_1), GodDemonUIUtil.GetDefenseSlotAddSign(_1));
		return actorSignCareerCtrl;
	}

	public static void SetInfo(CharInstanceInfo _1, Transform _1)
	{
		ActorSignCareerCtrl actorSignCareerCtrl = Get(_1);
		if (!(null == actorSignCareerCtrl))
		{
			actorSignCareerCtrl.UpdateInfo(_1.m_charId);
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(_1.m_charId);
			if (configDataCharacterInfo != null)
			{
				actorSignCareerCtrl.UpdateGodDemonSlotAddInfo(configDataCharacterInfo.ActorSign, GodDemonUIUtil.GetAttackSlotAddSign(_1), GodDemonUIUtil.GetDefenseSlotAddSign(_1));
			}
		}
	}

	public static void SetInfo(CharSimpleInfo _1, Transform _1)
	{
		if (_1 == null)
		{
			return;
		}
		ActorSignCareerCtrl actorSignCareerCtrl = Get(_1);
		if (!(null == actorSignCareerCtrl))
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(_1.CharId);
			if (configDataCharacterInfo != null)
			{
				actorSignCareerCtrl.UpdateInfo(_1.CharId);
				actorSignCareerCtrl.UpdateGodDemonSlotAddInfo(configDataCharacterInfo.ActorSign, GodDemonUIUtil.GetAttackSlotAddSign(_1), GodDemonUIUtil.GetDefenseSlotAddSign(_1));
			}
		}
	}

	public void SetDark(bool _1)
	{
		m_darkState.SetToUIStateExtra(_1 ? "Dark" : "Normal");
		m_llrEffect.SetActiveSafely(!_1 && CharacterUtil.IsURLCollectionChr(m_charId));
	}

	private void UpdateInfo(ActorSign _1, CareerType _1, int _1 = 0, bool _1 = false)
	{
		m_signIcon.sprite = AssetUtility.GetSprite(CommonUtility.GetPropertyPath(_1, _1));
		if (m_weakComp != null)
		{
			m_weakComp.ChangeSprite();
		}
		m_careerIcon.sprite = AssetUtility.GetSprite(CommonUtility.GetCareerPath(_1, _1));
		m_llrEffect.SetActiveSafely(CharacterUtil.IsURLCollectionChr(_1));
		m_godEffect.SetActiveSafely(_1 == ActorSign.ActorSign_God);
		m_demonEffect.SetActiveSafely(_1 == ActorSign.ActorSign_Demon);
		m_charId = _1;
	}

	private void UpdateInfo(int _1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(_1);
		if (configDataCharacterInfo != null)
		{
			UpdateInfo(configDataCharacterInfo.ActorSign, configDataCharacterInfo.Career, _1);
		}
	}

	private void UpdateGodDemonSlotAddInfo(ActorSign _1, ActorSign _1, ActorSign _1)
	{
		bool flag = GodDemonUIUtil.IsGodDemon(_1);
		bool flag2 = flag && _1 != ActorSign.ActorSign_Unknow;
		bool flag3 = flag && _1 != ActorSign.ActorSign_Unknow;
		m_shenmoUp.SetActiveSafely(flag2);
		if (flag2)
		{
			m_shenmoUp.SetToUIStateExtra(GetStateName(_1));
		}
		m_shenmoDown.SetActiveSafely(flag3);
		if (flag3)
		{
			m_shenmoDown.SetToUIStateExtra(GetStateName(_1));
		}
	}

	private string GetStateName(ActorSign _1)
	{
		return _1 switch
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
