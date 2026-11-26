using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.UI;
using Lens.Gameplay.Modules.ScreenGuide;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class DungeonPointItem : UIModule
{
	public class Const
	{
		public static string imgIcon = "imgIcon";

		public static string guidePoint = "guidePoint";

		public static string targetDirection = "targetDirection";

		public static string distance_label = "distance_label";

		public static string longPressAmount = "longPressAmount";
	}

	public bool showEffect;

	public Vector3 targetPos;

	public float tiggerRange;

	public RectTransform m_targetDirection;

	public LImage m_imgSelf;

	public RectTransform m_guidePointTransform;

	public UIEffectControl m_effect;

	public MainCityGuidePoint m_guidePoint;

	public override void Created()
	{
		bind.SetString(Const.imgIcon, "UI/Atlas/MapNode/tex_icon_mapnode_zhixian.png");
		bind.SetBool(Const.guidePoint, val: false);
		bind.SetBool(Const.targetDirection, val: false);
		bind.SetString(Const.distance_label, "");
		bind.SetFloat(Const.longPressAmount, 0f);
		m_targetDirection = bind.GetComponent<RectTransform>("targetDirection");
		m_imgSelf = bind.GetComponent<LImage>("imgSelf");
		m_guidePointTransform = bind.GetComponent<RectTransform>("guidePointTransform");
		m_effect = bind.GetComponent<UIEffectControl>("effect");
		m_guidePoint = bind.GetComponent<MainCityGuidePoint>("guidePoint");
		m_guidePoint.Init();
	}

	public override void OnOpen()
	{
		showEffect = false;
	}

	public override void OnHide()
	{
		showEffect = false;
		m_effect.Stop();
	}

	public void RefreshChallengeTarget(RectTransform guidePointViewPort, Vector3 pos)
	{
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		targetPos = pos;
		if (controllingEntity?.GetEntity<AliveEntity>() == null)
		{
			if (bind.Get<GameObject>(Const.guidePoint).activeSelf)
			{
				bind.SetBool(Const.guidePoint, val: false);
			}
			showEffect = false;
			return;
		}
		CommonLogicProcess(targetPos, guidePointViewPort);
		if (!showEffect)
		{
			m_effect.Play();
			showEffect = true;
		}
	}

	public void CommonLogicProcess(Vector3 entityPos, RectTransform guidePointViewPort)
	{
		m_guidePoint.RefreshTargetPos(entityPos.x, entityPos.y, entityPos.z, guidePointViewPort, tiggerRange);
	}

	public void ShowPointEffect()
	{
		if (bind.Get<GameObject>(Const.guidePoint).activeSelf)
		{
			m_effect.Play();
		}
	}

	public void SwitchIconType(EGuideIconType iconType)
	{
		if (iconType == EGuideIconType.Normal_Main)
		{
			bind.SetString(Const.imgIcon, "UI/Atlas/MapNode/tex_icon_mapnode_zhuxian.png");
		}
		else
		{
			bind.SetString(Const.imgIcon, "UI/Atlas/MapNode/tex_icon_mapnode_zhixian.png");
		}
	}
}
