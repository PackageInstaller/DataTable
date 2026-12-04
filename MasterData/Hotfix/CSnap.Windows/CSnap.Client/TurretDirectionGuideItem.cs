using CSnap.Core;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public sealed class TurretDirectionGuideItem : DirectionGuideItem
{
	private const string TeamateTowerBGPath = "Assets/GameRes/UI/Battle/Atlas/BattleMain/Com/Billboard/Img_BattleMain_Mark_Frm3.png";

	private const string EnemyTowerBGPath = "Assets/GameRes/UI/Battle/Atlas/BattleMain/Com/Billboard/Img_BattleMain_Mark_Frm2.png";

	[SerializeField]
	[Header("背景图")]
	private Image img_bg;

	protected override void OnShow()
	{
		base.OnShow();
		(MonoSingleton<UIViewManager>.Instance.GetWorld()?.GetService<IMessageSystem>("MessageService"))?.AddListenerCB<uint>(7102u, TakenDamagTurret);
	}

	protected override void OnHide()
	{
		base.OnHide();
		(MonoSingleton<UIViewManager>.Instance.GetWorld()?.GetService<IMessageSystem>("MessageService"))?.RemoveListenerCB<uint>(7102u, TakenDamagTurret);
	}

	public override void InitData(RectTransform _parentRectTrans, DirectionGuideDataBase _guideData)
	{
		base.InitData(_parentRectTrans, _guideData);
		if ((_guideData as DirectionGuideData_Turret).IsTeamate)
		{
			TakenDamagTurret(m_entityId);
		}
	}

	protected override void InitIcon(DirectionGuideDataBase _guideData)
	{
		bool flag = false;
		LevelMissionNavigation navigationXls = _guideData.NavigationXls;
		if (navigationXls != null && navigationXls.Icon != null && navigationXls.Icon.Count > 0)
		{
			string text = ((_guideData as DirectionGuideData_Turret).IsTeamate ? "Assets/GameRes/UI/Battle/Atlas/BattleMain/Com/Billboard/Img_BattleMain_Mark_Frm3.png" : "Assets/GameRes/UI/Battle/Atlas/BattleMain/Com/Billboard/Img_BattleMain_Mark_Frm2.png");
			string text2 = navigationXls.Icon.get_Item(0);
			if (!string.IsNullOrEmpty(text))
			{
				Sprite sprite = AssetFacade4Battle.LoadSprite(text);
				if (sprite != null)
				{
					img_bg.sprite = sprite;
				}
			}
			if (!string.IsNullOrEmpty(text2))
			{
				Sprite sprite2 = AssetFacade4Battle.LoadSprite(text2);
				if (sprite2 != null)
				{
					flag = true;
					IconImage.sprite = sprite2;
					if (IconImage2 != null)
					{
						IconImage2.sprite = sprite2;
					}
				}
			}
		}
		UIUtils.SetActive(IconTrans.gameObject, flag);
		UIUtils.SetActive(ArrowGoArr[0], flag: true);
		UIUtils.SetActive(ArrowGoArr[1], flag: false);
	}

	private void TakenDamagTurret(uint entityId)
	{
		if (m_entityId == entityId)
		{
			PlayAnimation("Ani_DirectionGuide_Attack");
		}
	}
}
