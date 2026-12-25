using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class ULRCollectCharActor : ULRCollectActorBase
{
	public ConfigDataULRBoxCardInfo m_cardInfo;

	public static ULRCollectCharActor CreateActor(ULRCollectSlotSetting p1, ConfigDataULRBoxCardInfo p2)
	{
		if (p1 == null)
		{
			return null;
		}
		GameObject gameObject = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>(p2.CardAsset), p1.transform);
		if (gameObject == null)
		{
			return null;
		}
		ULRCollectCharActor uLRCollectCharActor = GameObjectUtility.AddControllerToGameObject<ULRCollectCharActor>(gameObject);
		uLRCollectCharActor.InitData(p1, p2);
		return uLRCollectCharActor;
	}

	public void InitData(ULRCollectSlotSetting p1, ConfigDataULRBoxCardInfo p2)
	{
		m_slotSetting = p1;
		m_cardInfo = p2;
		m_maxScale = (float)m_cardInfo.MaxScale / 100f;
		m_minScale = (float)m_cardInfo.MInScale / 100f;
		m_minRotateY = m_cardInfo.MinRaotate;
		m_maxRotateY = 360 - m_cardInfo.MinRaotate;
		m_idleAni = "DianCang_yuxi_KaPai_Idle";
		OnInit();
	}

	public override void PlayClickAnimation()
	{
		PlayAnimation("DianCang_yuxi_KaPai_ShowClick", p2: false);
	}

	public override void PointClick()
	{
		PlayClickAnimation();
		Singleton<EventManager>.Instance._0024cOb(EventID.ULR_Type_Click, m_slotSetting.m_type, m_cardInfo.ID);
		AudioPlayUtility.PlayUISound("UI_Collection_ButtonClick_KaPian");
	}
}
