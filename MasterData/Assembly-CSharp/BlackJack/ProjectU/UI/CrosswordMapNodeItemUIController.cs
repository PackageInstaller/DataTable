using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CrosswordMapNodeItemUIController : UIControllerBase
{
	private const string m_emptyStateName = "EmptyFont";

	private const string m_noneStateName = "None";

	private const string m_fixNormalStateName = "NormalFont";

	private const string m_fixRightStateName = "RightFont2";

	private const string m_fixWrongStateName = "LockFont2";

	private const string m_dragStateName = "DragFont";

	private const string m_fillRightStateName = "RightFont";

	private const string m_fillWrongStateName = "LockFont";

	private int m_nodeId;

	private int m_wordId;

	private int m_wordIndex;

	private CrosswordDragCtrl m_dragCtrl;

	[AutoBind("./FontText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Fx", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightEffectObj;

	public bool IsFix
	{
		get
		{
			ConfigDataCrosswordMapNodeInfo configDataCrosswordMapNodeInfo = ConfigDataLoader.Instance.GetConfigDataCrosswordMapNodeInfo(m_nodeId);
			if (configDataCrosswordMapNodeInfo != null)
			{
				return configDataCrosswordMapNodeInfo.WordId != 0;
			}
			return true;
		}
	}

	public bool IsEmpty => ConfigDataLoader.Instance.GetConfigDataCrosswordMapNodeInfo(m_nodeId) == null;

	public int NodeId => m_nodeId;

	public RectTransform Rect => gameObject.GetComponent<RectTransform>();

	public event Action<int> EventOnItemClick;

	public event Action<int> EventOnItemDragStart;

	public event Action<Vector2> EventOnItemDragEnd;

	public event Action<Vector2> EventOnItemDragging;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		gameObject.AddComponent<CrosswordDragCtrl>();
	}

	public void InitInfo(int _1)
	{
		m_dragCtrl = gameObject.GetComponent<CrosswordDragCtrl>();
		m_dragCtrl.InitDragEvent(OnButtonDragStart, OnButtonDragging, OnButtonDragEnd, OnButtonClick);
		m_nodeId = _1;
		ConfigDataCrosswordMapNodeInfo configDataCrosswordMapNodeInfo = ConfigDataLoader.Instance.GetConfigDataCrosswordMapNodeInfo(m_nodeId);
		m_wordId = configDataCrosswordMapNodeInfo?.WordId ?? 0;
		m_wordIndex = -1;
		if (IsEmpty)
		{
			m_dragCtrl.enabled = false;
			m_stateCtrl.SetToUIStateExtra("None");
			return;
		}
		if (m_wordId == 0)
		{
			m_dragCtrl.enabled = true;
			m_stateCtrl.SetToUIStateExtra("EmptyFont");
			return;
		}
		m_dragCtrl.enabled = false;
		m_stateCtrl.SetToUIStateExtra("NormalFont");
		ConfigDataCrosswordDictionaryInfo configDataCrosswordDictionaryInfo = ConfigDataLoader.Instance.GetConfigDataCrosswordDictionaryInfo(configDataCrosswordMapNodeInfo.WordId);
		m_text.SetTextSafely(configDataCrosswordDictionaryInfo.WordStr);
	}

	public void UpdateItem(int _1, int _1, bool _1, bool _1, bool _1, bool _1 = true)
	{
		if (IsFix)
		{
			m_rightEffectObj.SetActiveSafely((_1 & _1) && !m_stateCtrl.CheckCurrentUIState("RightFont2"));
			CommonUIStateController stateCtrl = m_stateCtrl;
			string text;
			if (_1)
			{
				text = "RightFont2";
			}
			else
			{
				text = (_1 ? "LockFont2" : "NormalFont");
			}
			stateCtrl.SetToUIStateExtra(text);
			return;
		}
		int wordId = m_wordId;
		m_wordId = _1;
		m_wordIndex = _1;
		m_rightEffectObj.SetActiveSafely(_1: false);
		ConfigDataCrosswordDictionaryInfo configDataCrosswordDictionaryInfo = ConfigDataLoader.Instance.GetConfigDataCrosswordDictionaryInfo(m_wordId);
		if (configDataCrosswordDictionaryInfo != null)
		{
			m_text.SetTextSafely(configDataCrosswordDictionaryInfo.WordStr);
			if (_1)
			{
				m_stateCtrl.SetToUIStateExtra("DragFont");
				return;
			}
			if ((_1 & _1) && !m_stateCtrl.CheckCurrentUIState("RightFont") && wordId != m_wordId)
			{
				m_rightEffectObj.SetActiveSafely(_1: true);
			}
			m_stateCtrl.SetToUIStateExtra(_1 ? "RightFont" : "LockFont");
		}
		else
		{
			m_text.SetTextSafely(string.Empty);
			m_stateCtrl.SetToUIStateExtra("EmptyFont");
		}
	}

	private void OnButtonClick()
	{
		if (!IsFix && !IsEmpty && EventOnItemClick != null)
		{
			EventOnItemClick(m_nodeId);
		}
	}

	private void OnButtonDragStart()
	{
		if (!IsFix && !IsEmpty && EventOnItemDragStart != null)
		{
			EventOnItemDragStart(m_wordIndex);
		}
	}

	private void OnButtonDragging(Vector2 _1)
	{
		if (!IsFix && !IsEmpty && EventOnItemDragging != null)
		{
			EventOnItemDragging(_1);
		}
	}

	private void OnButtonDragEnd(Vector2 _1)
	{
		if (!IsFix && !IsEmpty && EventOnItemDragEnd != null)
		{
			EventOnItemDragEnd(_1);
		}
	}
}
