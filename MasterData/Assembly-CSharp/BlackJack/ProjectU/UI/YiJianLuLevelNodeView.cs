using System;
using System.Text;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class YiJianLuLevelNodeView : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./SelectedAni", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectStateCtrl;

	[AutoBind("./Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgBg;

	[AutoBind("./ImageSelected", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgSelected;

	[AutoBind("./ImageLock", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgLock;

	[AutoBind("./TextLock", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_txtLock;

	[AutoBind("./ButterFlyAni", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_butterflyAniRoot;

	[AutoBind("./HeadImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgHead;

	[AutoBind("./FontImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_imgComplete;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtName;

	[AutoBind("./Lines/LineLeft", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_lineLeft;

	[AutoBind("./Lines/LineRight", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_lineRight;

	[AutoBind("./Lines/LineBottom", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_lineBottom;

	[AutoBind("./Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn;

	[SerializeField]
	private Text m_txtDebug;

	[AutoBind("./YongBinButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_yongBingButton;

	public YiJianLuLevelNodeVO NodeVO { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		RefreshConnectors(YiJianLuLevelNodeConnectorDir.None, YiJianLuLevelNodeConnectorDir.None, YiJianLuLevelNodeViewType.None);
		SetButtonClickListener("m_yongBingButton", OnYongBingButtonClick);
	}

	public void SetActive(bool p1)
	{
		gameObject.SetActiveSafely(p1);
		if (!p1)
		{
			NodeVO = null;
			SetOnClickListener(null);
		}
	}

	public void SetOnClickListener(Action<UIControllerBase> p1)
	{
		SetButtonClickListener("m_btn", p1);
	}

	public void Inflate(YiJianLuLevelNodeVO p1, YiJianLuLevelNodeManager p2, bool p3)
	{
		NodeVO = p1;
		ConfigDataSwordCompetitionPointInfo levelInfo = p1.LevelInfo;
		YiJianLuLevelNodeViewType nodeViewType = levelInfo.GetNodeViewType();
		bool flag = YiJianLuHelper.IsLevelUnlock(levelInfo);
		bool flag2 = YiJianLuHelper.IsLevelCompleted(levelInfo);
		Sprite sprite = AssetUtility.GetSprite(levelInfo.HeadImage);
		m_imgHead.SetSpriteSafely(sprite);
		m_imgHead.SetAlpha((sprite == null) ? 0f : 1f);
		m_txtName.SetTextSafely(levelInfo.GetLocName());
		RefreshBg(nodeViewType);
		SetUnlockState(flag);
		SetSelectState(p3, p2: true);
		SetCompleteState(flag2 & flag);
		YiJianLuLevelNodeConnectorDir connectorDirsData = GetConnectorDirsData(p1, p2, out var p4);
		RefreshConnectors(connectorDirsData, p4, nodeViewType);
		RefreshDebugText();
		m_yongBingButton.SetActiveSafely(HasYongBingPool());
	}

	public YiJianLuLevelNodeConnectorDir GetConnectorDirsData(YiJianLuLevelNodeVO p1, YiJianLuLevelNodeManager p2, out YiJianLuLevelNodeConnectorDir p3)
	{
		YiJianLuLevelNodeConnectorDir yiJianLuLevelNodeConnectorDir = YiJianLuLevelNodeConnectorDir.None;
		p3 = YiJianLuLevelNodeConnectorDir.None;
		ConfigDataSwordCompetitionPointInfo levelInfo = p1.LevelInfo;
		YiJianLuLevelNodeViewType nodeViewType = levelInfo.GetNodeViewType();
		YiJianLuLevelNodeVO yiJianLuLevelNodeVO = p2.TryGetBottomNeighbor(p1);
		if (yiJianLuLevelNodeVO != null && levelInfo.UnlockPointIds.Contains(yiJianLuLevelNodeVO.LevelInfo.ID))
		{
			yiJianLuLevelNodeConnectorDir |= YiJianLuLevelNodeConnectorDir.Bottom;
			if (YiJianLuHelper.IsLevelUnlock(yiJianLuLevelNodeVO.LevelInfo))
			{
				p3 |= YiJianLuLevelNodeConnectorDir.Bottom;
			}
		}
		if (nodeViewType == YiJianLuLevelNodeViewType.Main)
		{
			YiJianLuLevelNodeVO yiJianLuLevelNodeVO2 = p2.TryGetLeftNeighbor(p1);
			if (yiJianLuLevelNodeVO2 != null && levelInfo.UnlockPointIds.Contains(yiJianLuLevelNodeVO2.LevelInfo.ID))
			{
				yiJianLuLevelNodeConnectorDir |= YiJianLuLevelNodeConnectorDir.Left;
				if (YiJianLuHelper.IsLevelUnlock(yiJianLuLevelNodeVO2.LevelInfo))
				{
					p3 |= YiJianLuLevelNodeConnectorDir.Left;
				}
			}
			YiJianLuLevelNodeVO yiJianLuLevelNodeVO3 = p2.TryGetRightNeighbor(p1);
			if (yiJianLuLevelNodeVO3 != null && levelInfo.UnlockPointIds.Contains(yiJianLuLevelNodeVO3.LevelInfo.ID))
			{
				yiJianLuLevelNodeConnectorDir |= YiJianLuLevelNodeConnectorDir.Right;
				if (YiJianLuHelper.IsLevelUnlock(yiJianLuLevelNodeVO3.LevelInfo))
				{
					p3 |= YiJianLuLevelNodeConnectorDir.Right;
				}
			}
		}
		return yiJianLuLevelNodeConnectorDir;
	}

	public void RefreshBg(YiJianLuLevelNodeViewType p1)
	{
		string imgBgRes = GetImgBgRes(p1);
		m_imgBg.SetSpriteSafely(AssetUtility.GetSprite(imgBgRes));
	}

	public void RefreshConnectors(YiJianLuLevelNodeConnectorDir p1, YiJianLuLevelNodeConnectorDir p2, YiJianLuLevelNodeViewType p3)
	{
		bool flag = YiJianLuHelper.HasLeftConnectorFlag(p1);
		if (flag)
		{
			bool p4 = YiJianLuHelper.HasLeftConnectorFlag(p2);
			SetConnerctorState(p3, YiJianLuLevelNodeConnectorDir.Left, p4);
		}
		m_lineLeft.SetActiveSafely(flag);
		bool flag2 = YiJianLuHelper.HasRightConnectorFlag(p1);
		if (flag2)
		{
			bool p5 = YiJianLuHelper.HasRightConnectorFlag(p2);
			SetConnerctorState(p3, YiJianLuLevelNodeConnectorDir.Right, p5);
		}
		m_lineRight.SetActiveSafely(flag2);
		bool flag3 = YiJianLuHelper.HasBottomConnectorFlag(p1);
		if (flag3)
		{
			bool p6 = YiJianLuHelper.HasBottomConnectorFlag(p2);
			SetConnerctorState(p3, YiJianLuLevelNodeConnectorDir.Bottom, p6);
		}
		m_lineBottom.SetActiveSafely(flag3);
	}

	public void SetSelectState(bool p1, bool p2)
	{
		if (p1)
		{
			m_selectStateCtrl.SetToUIStateExtra(p2 ? "SelectedLoop" : "SelectedAni");
			m_imgSelected.SetActiveSafely(p2: true);
			m_imgSelected.SetAlpha(1f);
			if (p2)
			{
				m_imgSelected.GetComponent<CanvasGroup>().SetAlpha(1f);
			}
		}
		else
		{
			m_selectStateCtrl.SetToUIStateExtra("None");
			m_imgSelected.SetActiveSafely(p2: false);
		}
	}

	public void SetUnlockState(bool p1)
	{
		m_stateCtrl.SetToUIStateExtra(p1 ? "Normal" : "Lock");
	}

	public void SetCompleteState(bool p1)
	{
		m_imgComplete.SetActiveSafely(p1);
	}

	public void SetConnerctorState(YiJianLuLevelNodeViewType p1, YiJianLuLevelNodeConnectorDir p2, bool p3)
	{
		string connectorStateName = GetConnectorStateName(p1);
		switch (p2)
		{
		case YiJianLuLevelNodeConnectorDir.Left:
			m_lineLeft.SetToUIStateExtra(p3 ? connectorStateName : "Lock");
			break;
		case YiJianLuLevelNodeConnectorDir.Right:
			m_lineRight.SetToUIStateExtra(p3 ? connectorStateName : "Lock");
			break;
		case YiJianLuLevelNodeConnectorDir.Bottom:
			m_lineBottom.SetToUIStateExtra(p3 ? connectorStateName : "Lock");
			break;
		case YiJianLuLevelNodeConnectorDir.Left | YiJianLuLevelNodeConnectorDir.Right:
			break;
		}
	}

	private string GetImgBgRes(YiJianLuLevelNodeViewType p1)
	{
		return p1 switch
		{
			YiJianLuLevelNodeViewType.Main => "Assets/GameProject/RuntimeAssets/UI/UIImage/YiJianLu_ABS/Border_Ditu_08.png@Border_Ditu_08", 
			YiJianLuLevelNodeViewType.Branch => "Assets/GameProject/RuntimeAssets/UI/UIImage/YiJianLu_ABS/Border_Ditu_07.png@Border_Ditu_07", 
			YiJianLuLevelNodeViewType.Villain => "Assets/GameProject/RuntimeAssets/UI/UIImage/YiJianLu_ABS/Border_Ditu_06.png@Border_Ditu_06", 
			_ => string.Empty, 
		};
	}

	private string GetConnectorStateName(YiJianLuLevelNodeViewType p1)
	{
		return p1 switch
		{
			YiJianLuLevelNodeViewType.Main => "Yellow", 
			YiJianLuLevelNodeViewType.Branch => "Green", 
			YiJianLuLevelNodeViewType.Villain => "Purple", 
			_ => "Lock", 
		};
	}

	public void RefreshDebugText()
	{
		if (!YiJianLuLevelGraphUICtrl.EnableShowDebugInfo)
		{
			m_txtDebug.SetActiveSafely(p2: false);
			return;
		}
		if (m_txtDebug == null)
		{
			Transform transform = base.transform.Find("txtDebug");
			if (transform == null)
			{
				transform = new GameObject("txtDebug", typeof(RectTransform), typeof(Text), typeof(Outline)).transform;
				transform.SetParent(base.transform, worldPositionStays: false);
				transform.SetAsLastSibling();
				(transform as RectTransform).anchoredPosition = new Vector2(30f, -75f);
				(transform as RectTransform).sizeDelta = new Vector2(200f, 60f);
			}
			m_txtDebug = transform.gameObject.GetOrAddComponent<Text>();
			m_txtDebug.font = m_txtName.font;
			m_txtDebug.fontSize = 34;
			m_txtDebug.color = Color.white;
			m_txtDebug.raycastTarget = false;
			m_txtDebug.supportRichText = true;
			m_txtDebug.alignment = TextAnchor.MiddleCenter;
			m_txtDebug.verticalOverflow = VerticalWrapMode.Overflow;
			m_txtDebug.horizontalOverflow = HorizontalWrapMode.Overflow;
		}
		if (NodeVO == null || NodeVO.LevelInfo == null)
		{
			m_txtDebug.SetTextSafely(string.Empty);
		}
		else
		{
			ConfigDataSwordCompetitionPointInfo levelInfo = NodeVO.LevelInfo;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(levelInfo.ID);
			stringBuilder.Append(", ");
			stringBuilder.Append(JsonConvert.SerializeObject(levelInfo.NameNums));
			stringBuilder.Append(", ");
			stringBuilder.Append(levelInfo.SwordCompetitionType.ToString().Replace("SwordCompetitionType_", string.Empty));
			if (levelInfo.SwordCompetitionType == SwordCompetitionType.SwordCompetitionType_Battle)
			{
				stringBuilder.Append(", ");
				stringBuilder.Append(levelInfo.SwordCompetitionBattleId);
				m_txtDebug.SetColorSafely(Color.green);
			}
			else if (levelInfo.SwordCompetitionType == SwordCompetitionType.SwordCompetitionType_Dialog)
			{
				stringBuilder.Append(", ");
				stringBuilder.Append(levelInfo.DialogPointId);
				m_txtDebug.SetColorSafely(new Color(0f, 13f / 15f, 1f));
			}
			m_txtDebug.SetTextSafely(stringBuilder.ToString());
		}
		m_txtDebug.SetActiveSafely(p2: true);
	}

	private void OnYongBingButtonClick(UIControllerBase p1)
	{
		if (HasYongBingPool())
		{
			RiftYongBingPanelUITask.StartUITask(new Vector2(0.3f, -1.3f), m_yongBingButton.gameObject);
		}
	}

	private bool HasYongBingPool()
	{
		if (NodeVO.LevelInfo.BattleInfo == null)
		{
			return false;
		}
		return RiftYongBingPanelUITask.HasYongBingPool(NodeVO.LevelInfo.BattleInfo.BattleSceneId);
	}
}
