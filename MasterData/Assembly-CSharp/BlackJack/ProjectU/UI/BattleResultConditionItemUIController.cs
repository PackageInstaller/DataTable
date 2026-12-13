using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleResultConditionItemUIController : BattleResultProcessUIController
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./DescGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_contentText;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_iconObj;

	[AutoBind("./IconImageGrey", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_iconObj2;

	private bool m_isComplete;

	private float m_curTime;

	private const float m_showInterval = 0.1f;

	public override bool canStart => m_isComplete;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	protected override void OnStartProcess()
	{
		m_curTime = 0.1f;
	}

	public void UpdateView(string _1, bool _1)
	{
		m_isComplete = _1;
		m_contentText.text = _1;
		SetState(_1: false, null);
	}

	public void SetState(bool _1, Action<bool> _1)
	{
		string text = (_1 ? "Normal" : "Grey");
		m_mainStateCtrl.SetToUIStateExtra(text, _1: false, _1: true, _1);
	}

	public void SwapIconPos(BattleResultConditionItemUIController _1)
	{
		Vector3 localPosition = m_iconObj.transform.localPosition;
		Vector3 localPosition2 = _1.m_iconObj.transform.localPosition;
		m_iconObj.transform.localPosition = localPosition2;
		m_iconObj2.transform.localPosition = localPosition2;
		_1.m_iconObj.transform.localPosition = localPosition;
		_1.m_iconObj2.transform.localPosition = localPosition;
	}

	private void Update()
	{
		if (isStart)
		{
			m_curTime -= Time.deltaTime;
			if (m_curTime < 0f)
			{
				SetState(_1: true, null);
				End();
			}
		}
	}
}
