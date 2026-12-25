using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SoulAbyssNewHardSweepDamageRewardItemUIController : UIControllerBase
{
	[AutoBind("./CommonItemIconUIPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_commonIconItem;

	public CommonItemIconUIController CommonIconItemCtrl { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		CommonIconItemCtrl = m_commonIconItem.AddPrefabController<CommonItemIconUIController>();
	}
}
