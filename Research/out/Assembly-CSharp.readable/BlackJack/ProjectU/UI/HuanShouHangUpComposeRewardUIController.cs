using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouHangUpComposeRewardUIController : UIControllerBase
{
	private int m_composeId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	public event Action<int, GameObject> EventOnButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		RectTransform component = gameObject.GetComponent<RectTransform>();
		if (component != null)
		{
			component.anchorMax = new Vector2(0f, 0.5f);
			component.anchorMin = new Vector2(0f, 0.5f);
			component.pivot = new Vector2(0.5f, 0.5f);
		}
		SetButtonClickListener("m_button", OnButtonClick);
	}

	public void UpdateItem(int p1, int p2, int p3, float p4)
	{
		m_composeId = p1;
		ConfigDataSBSectHuanShouCrystalComposeInfo configDataSBSectHuanShouCrystalComposeInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalComposeInfo(p1);
		if (configDataSBSectHuanShouCrystalComposeInfo != null)
		{
			bool flag = GameStaticVar.gamePlayer._0024BEe(p2, out var p5);
			CommonUIStateController stateCtrl = m_stateCtrl;
			string p6;
			if (flag)
			{
				p6 = "CanOpen";
			}
			else
			{
				p6 = ((p5 == 13624) ? "Open" : "Normal");
			}
			stateCtrl.SetToUIStateExtra(p6);
			m_text.text = configDataSBSectHuanShouCrystalComposeInfo.FragmentCount.ToString();
			RectTransform component = gameObject.GetComponent<RectTransform>();
			if (component != null)
			{
				Vector2 anchoredPosition = component.anchoredPosition;
				anchoredPosition.x = (float)configDataSBSectHuanShouCrystalComposeInfo.FragmentCount * 1f / (float)p3 * p4;
				component.anchoredPosition = anchoredPosition;
			}
		}
	}

	private void OnButtonClick(UIControllerBase p1)
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(m_composeId, gameObject);
		}
	}
}
