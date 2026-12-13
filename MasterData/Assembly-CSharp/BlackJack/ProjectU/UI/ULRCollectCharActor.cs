using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class ULRCollectCharActor : ULRCollectActorBase
{
	public ConfigDataULRBoxCardInfo m_cardInfo;

	public static ULRCollectCharActor CreateActor(ULRCollectSlotSetting _1, ConfigDataULRBoxCardInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		GameObject gameObject = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>(_1.CardAsset), _1.transform);
		if (gameObject == null)
		{
			return null;
		}
		ULRCollectCharActor uLRCollectCharActor = GameObjectUtility.AddControllerToGameObject<ULRCollectCharActor>(gameObject);
		uLRCollectCharActor.InitData(_1, _1);
		return uLRCollectCharActor;
	}

	public void InitData(ULRCollectSlotSetting _1, ConfigDataULRBoxCardInfo _1)
	{
		m_slotSetting = _1;
		m_cardInfo = _1;
		m_maxScale = (float)m_cardInfo.MaxScale / 100f;
		m_minScale = (float)m_cardInfo.MInScale / 100f;
		m_minRotateY = m_cardInfo.MinRaotate;
		m_maxRotateY = 360 - m_cardInfo.MinRaotate;
		m_idleAni = "DianCang_yuxi_KaPai_Idle";
		OnInit();
	}

	public override void PlayClickAnimation()
	{
		PlayAnimation("DianCang_yuxi_KaPai_ShowClick", _1: false);
	}

	public override void PointClick()
	{
		PlayClickAnimation();
		Singleton<EventManager>.Instance._0024SNb(EventID.ULR_Type_Click, m_slotSetting.m_type, m_cardInfo.ID);
		AudioPlayUtility.PlayUISound("UI_Collection_ButtonClick_KaPian");
	}
}
