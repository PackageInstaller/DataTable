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

	public void SetActive(bool _1)
	{
		gameObject.SetActiveSafely(_1);
		if (!_1)
		{
			NodeVO = null;
			SetOnClickListener(null);
		}
	}

	public void SetOnClickListener(Action<UIControllerBase> _1)
	{
		SetButtonClickListener("m_btn", _1);
	}

	public void Inflate(YiJianLuLevelNodeVO _1, YiJianLuLevelNodeManager _1, bool _1)
	{
		NodeVO = _1;
		ConfigDataSwordCompetitionPointInfo levelInfo = _1.LevelInfo;
		YiJianLuLevelNodeViewType nodeViewType = levelInfo.GetNodeViewType();
		bool flag = YiJianLuHelper.IsLevelUnlock(levelInfo);
		bool flag2 = YiJianLuHelper.IsLevelCompleted(levelInfo);
		Sprite sprite = AssetUtility.GetSprite(levelInfo.HeadImage);
		m_imgHead.SetSpriteSafely(sprite);
		m_imgHead.SetAlpha((sprite == null) ? 0f : 1f);
		m_txtName.SetTextSafely(levelInfo.GetLocName());
		RefreshBg(nodeViewType);
		SetUnlockState(flag);
		SetSelectState(_1, _1: true);
		SetCompleteState(flag2 & flag);
		YiJianLuLevelNodeConnectorDir connectorDirsData = GetConnectorDirsData(_1, _1, out var _2);
		RefreshConnectors(connectorDirsData, _2, nodeViewType);
		RefreshDebugText();
		m_yongBingButton.SetActiveSafely(HasYongBingPool());
	}

	public YiJianLuLevelNodeConnectorDir GetConnectorDirsData(YiJianLuLevelNodeVO _1, YiJianLuLevelNodeManager _1, out YiJianLuLevelNodeConnectorDir _1)
	{
		YiJianLuLevelNodeConnectorDir yiJianLuLevelNodeConnectorDir = YiJianLuLevelNodeConnectorDir.None;
		_1 = YiJianLuLevelNodeConnectorDir.None;
		ConfigDataSwordCompetitionPointInfo levelInfo = _1.LevelInfo;
		YiJianLuLevelNodeViewType nodeViewType = levelInfo.GetNodeViewType();
		YiJianLuLevelNodeVO yiJianLuLevelNodeVO = _1.TryGetBottomNeighbor(_1);
		if (yiJianLuLevelNodeVO != null && levelInfo.UnlockPointIds.Contains(yiJianLuLevelNodeVO.LevelInfo.ID))
		{
			yiJianLuLevelNodeConnectorDir |= YiJianLuLevelNodeConnectorDir.Bottom;
			if (YiJianLuHelper.IsLevelUnlock(yiJianLuLevelNodeVO.LevelInfo))
			{
				_1 |= YiJianLuLevelNodeConnectorDir.Bottom;
			}
		}
		if (nodeViewType == YiJianLuLevelNodeViewType.Main)
		{
			YiJianLuLevelNodeVO yiJianLuLevelNodeVO2 = _1.TryGetLeftNeighbor(_1);
			if (yiJianLuLevelNodeVO2 != null && levelInfo.UnlockPointIds.Contains(yiJianLuLevelNodeVO2.LevelInfo.ID))
			{
				yiJianLuLevelNodeConnectorDir |= YiJianLuLevelNodeConnectorDir.Left;
				if (YiJianLuHelper.IsLevelUnlock(yiJianLuLevelNodeVO2.LevelInfo))
				{
					_1 |= YiJianLuLevelNodeConnectorDir.Left;
				}
			}
			YiJianLuLevelNodeVO yiJianLuLevelNodeVO3 = _1.TryGetRightNeighbor(_1);
			if (yiJianLuLevelNodeVO3 != null && levelInfo.UnlockPointIds.Contains(yiJianLuLevelNodeVO3.LevelInfo.ID))
			{
				yiJianLuLevelNodeConnectorDir |= YiJianLuLevelNodeConnectorDir.Right;
				if (YiJianLuHelper.IsLevelUnlock(yiJianLuLevelNodeVO3.LevelInfo))
				{
					_1 |= YiJianLuLevelNodeConnectorDir.Right;
				}
			}
		}
		return yiJianLuLevelNodeConnectorDir;
	}

	public void RefreshBg(YiJianLuLevelNodeViewType _1)
	{
		string imgBgRes = GetImgBgRes(_1);
		m_imgBg.SetSpriteSafely(AssetUtility.GetSprite(imgBgRes));
	}

	public void RefreshConnectors(YiJianLuLevelNodeConnectorDir _1, YiJianLuLevelNodeConnectorDir _1, YiJianLuLevelNodeViewType _1)
	{
		bool flag = YiJianLuHelper.HasLeftConnectorFlag(_1);
		if (flag)
		{
			bool flag2 = YiJianLuHelper.HasLeftConnectorFlag(_1);
			SetConnerctorState(_1, YiJianLuLevelNodeConnectorDir.Left, flag2);
		}
		m_lineLeft.SetActiveSafely(flag);
		bool flag3 = YiJianLuHelper.HasRightConnectorFlag(_1);
		if (flag3)
		{
			bool flag4 = YiJianLuHelper.HasRightConnectorFlag(_1);
			SetConnerctorState(_1, YiJianLuLevelNodeConnectorDir.Right, flag4);
		}
		m_lineRight.SetActiveSafely(flag3);
		bool flag5 = YiJianLuHelper.HasBottomConnectorFlag(_1);
		if (flag5)
		{
			bool flag6 = YiJianLuHelper.HasBottomConnectorFlag(_1);
			SetConnerctorState(_1, YiJianLuLevelNodeConnectorDir.Bottom, flag6);
		}
		m_lineBottom.SetActiveSafely(flag5);
	}

	public void SetSelectState(bool _1, bool _1)
	{
		if (_1)
		{
			m_selectStateCtrl.SetToUIStateExtra(_1 ? "SelectedLoop" : "SelectedAni");
			m_imgSelected.SetActiveSafely(_1: true);
			m_imgSelected.SetAlpha(1f);
			if (_1)
			{
				m_imgSelected.GetComponent<CanvasGroup>().SetAlpha(1f);
			}
		}
		else
		{
			m_selectStateCtrl.SetToUIStateExtra("None");
			m_imgSelected.SetActiveSafely(_1: false);
		}
	}

	public void SetUnlockState(bool _1)
	{
		m_stateCtrl.SetToUIStateExtra(_1 ? "Normal" : "Lock");
	}

	public void SetCompleteState(bool _1)
	{
		m_imgComplete.SetActiveSafely(_1);
	}

	public void SetConnerctorState(YiJianLuLevelNodeViewType _1, YiJianLuLevelNodeConnectorDir _1, bool _1)
	{
		string connectorStateName = GetConnectorStateName(_1);
		switch (_1)
		{
		case YiJianLuLevelNodeConnectorDir.Left:
			m_lineLeft.SetToUIStateExtra(_1 ? connectorStateName : "Lock");
			break;
		case YiJianLuLevelNodeConnectorDir.Right:
			m_lineRight.SetToUIStateExtra(_1 ? connectorStateName : "Lock");
			break;
		case YiJianLuLevelNodeConnectorDir.Bottom:
			m_lineBottom.SetToUIStateExtra(_1 ? connectorStateName : "Lock");
			break;
		case YiJianLuLevelNodeConnectorDir.Left | YiJianLuLevelNodeConnectorDir.Right:
			break;
		}
	}

	private string GetImgBgRes(YiJianLuLevelNodeViewType _1)
	{
		return _1 switch
		{
			YiJianLuLevelNodeViewType.Main => "Assets/GameProject/RuntimeAssets/UI/UIImage/YiJianLu_ABS/Border_Ditu_08.png@Border_Ditu_08", 
			YiJianLuLevelNodeViewType.Branch => "Assets/GameProject/RuntimeAssets/UI/UIImage/YiJianLu_ABS/Border_Ditu_07.png@Border_Ditu_07", 
			YiJianLuLevelNodeViewType.Villain => "Assets/GameProject/RuntimeAssets/UI/UIImage/YiJianLu_ABS/Border_Ditu_06.png@Border_Ditu_06", 
			_ => string.Empty, 
		};
	}

	private string GetConnectorStateName(YiJianLuLevelNodeViewType _1)
	{
		return _1 switch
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
			m_txtDebug.SetActiveSafely(_1: false);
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
		m_txtDebug.SetActiveSafely(_1: true);
	}

	private void OnYongBingButtonClick(UIControllerBase _1)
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
