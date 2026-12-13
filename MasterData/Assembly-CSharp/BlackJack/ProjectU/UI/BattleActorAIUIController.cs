using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleActorAIUIController : UIControllerBase
{
	private readonly List<AIDescItemUIController> m_descItems = new List<AIDescItemUIController>();

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_root;

	[AutoBind("./CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./DescItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_descItem;

	[AutoBind("./ActorName/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_actorName;

	[AutoBind("./TransformParent/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_content;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_closeButton", OnColseButtonClick);
	}

	public void ShowOrHideActorAIPanel(BattleActorInfo _1)
	{
		if (_1 == null)
		{
			m_root.SetActiveSafely(_1: false);
			return;
		}
		m_actorName.text = $"{_1.Name}:{_1.ActorId}:{_1.CharacterId}";
		m_descItems.ForEach((AIDescItemUIController aIDescItemUIController) =>
		{
			aIDescItemUIController.SetActiveSafely(_1: false);
		});
		List<string> list = _1.BattleActor._0024cj();
		list.AddRange(_1.BattleActor._0024KbC()._0024piA());
		for (int num = 0; num < list.Count; num++)
		{
			if (m_descItems.Count <= num)
			{
				AIDescItemUIController item = GameObjectUtility.AddControllerToGameObject<AIDescItemUIController>(GameObjectInstanteUtil.Instantiate(m_descItem, m_content));
				m_descItems.Add(item);
			}
			m_descItems.get_Item(num).UpdateView(list.get_Item(num));
		}
		m_root.SetActiveSafely(_1: true);
	}

	private void OnColseButtonClick(UIControllerBase _1)
	{
		m_descItems.ForEach((AIDescItemUIController aIDescItemUIController) =>
		{
			aIDescItemUIController.SetActiveSafely(_1: false);
		});
		m_root.SetActiveSafely(_1: false);
	}
}
