using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;

namespace Lens.Gameplay.UI;

public class CellScenarioActorAttrTrainDay : UIModule
{
	protected const string IMG_LEVEL = "img_level";

	protected const string TXT_ATTR_NAME = "txt_attrName";

	protected const string TXT_ATTR_CUR = "txt_attrCur";

	protected const string IMG_ATTR_ICON = "img_attrIcon";

	protected const string GO_DOT = "go_dot";

	protected LImageBinderWrap<string> m_imgLevel;

	protected LTextMeshProUGUIBinderWrap<string> m_txtAttrName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtAttrCur;

	protected LImageBinderWrap<string> m_imgAttrIcon;

	protected GameObjectBinderWrapBool m_goDot;

	private bool _refresh;

	private int _attrId;

	private int _attrCur;

	private int _attrRank;

	private bool _isLast;

	private int _iconType;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgLevel = new LImageBinderWrap<string>("img_level", bind);
		m_txtAttrName = new LTextMeshProUGUIBinderWrap<string>("txt_attrName", bind);
		m_txtAttrCur = new LTextMeshProUGUIBinderWrap<string>("txt_attrCur", bind);
		m_imgAttrIcon = new LImageBinderWrap<string>("img_attrIcon", bind);
		m_goDot = new GameObjectBinderWrapBool("go_dot", bind);
	}

	public override void Created()
	{
	}

	public override void OnClose()
	{
		base.OnClose();
		if (_refresh)
		{
			AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVDataChange, OnAttrChange);
		}
	}

	public void Init(int attrId, int value, bool refresh = false, bool isLast = true, int iconType = 0)
	{
		_attrId = attrId;
		_refresh = refresh;
		_attrCur = value;
		_isLast = isLast;
		_attrRank = AzurWorld.scenarioManager.RuntimeData.GetAttrRankData(_attrCur).rating;
		_iconType = iconType;
		InitShow();
		if (_refresh)
		{
			AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVDataChange, OnAttrChange);
		}
	}

	private void InitShow()
	{
		TDGameEventsCulAttr data = TDBaseTable<TDGameEventsCulAttrTable, TDGameEventsCulAttr, int>.GetData(_attrId);
		if (data != null)
		{
			m_txtAttrName.Value = data.name.value;
		}
		m_txtAttrCur.Value = _attrCur.ToString();
		m_imgLevel.Value = GetAttrImgByRank(_attrRank);
		m_imgAttrIcon.Value = GetAttrImgByType(_attrId);
		m_goDot.Value = !_isLast;
	}

	private void OnAttrChange(EScenarioEvent id, VarList args)
	{
		AzurWorld.scenarioManager.RuntimeData.attributeValue.TryGetValue(_attrId, out _attrCur);
		_attrRank = AzurWorld.scenarioManager.RuntimeData.GetAttrRankData(_attrCur).rating;
		InitShow();
	}

	private string GetAttrImgByType(int attrId)
	{
		TDGameEventsCulAttr data = TDBaseTable<TDGameEventsCulAttrTable, TDGameEventsCulAttr, int>.GetData(_attrId);
		if (data != null && data.icon != null && data.icon.Length != 0)
		{
			if (_iconType == 0)
			{
				return data.icon[0];
			}
			if (data.icon.Length >= _iconType)
			{
				return data.icon[_iconType];
			}
			MJLog.LogError("图标类型传错了，配置里没有{0}", _iconType);
		}
		return attrId switch
		{
			101 => "UI/Icon/ScenarioIcon/tex_cul101010_common_icon_fire.PNG", 
			102 => "UI/Icon/ScenarioIcon/tex_cul101010_common_icon_heart.PNG", 
			103 => "UI/Icon/ScenarioIcon/tex_cul101010_common_icon_flower.PNG", 
			104 => "UI/Icon/ScenarioIcon/tex_cul101010_common_icon_eye.PNG", 
			_ => "", 
		};
	}

	private string GetAttrImgByRank(int rank)
	{
		if (AzurWorld.scenarioManager.RuntimeData.ActivityID == 60002)
		{
			switch (rank)
			{
			case 1:
				return "UI/Icon/ScenarioIcon/tex_cul104001_common_word_d.PNG";
			case 2:
				return "UI/Icon/ScenarioIcon/tex_cul104001_common_word_c.PNG";
			case 3:
				return "UI/Icon/ScenarioIcon/tex_cul104001_common_word_b.PNG";
			case 4:
				return "UI/Icon/ScenarioIcon/tex_cul104001_common_word_a.PNG";
			case 5:
				return "UI/Icon/ScenarioIcon/tex_cul104001_common_word_s.PNG";
			case 6:
				return "UI/Icon/ScenarioIcon/tex_cul104001_common_word_ss.PNG";
			case 7:
				return "UI/Icon/ScenarioIcon/tex_cul104001_common_word_sss.PNG";
			}
		}
		else
		{
			switch (rank)
			{
			case 1:
				return "UI/Icon/ScenarioIcon/tex_cul101010_common_word_d.PNG";
			case 2:
				return "UI/Icon/ScenarioIcon/tex_cul101010_common_word_c.PNG";
			case 3:
				return "UI/Icon/ScenarioIcon/tex_cul101010_common_word_b.PNG";
			case 4:
				return "UI/Icon/ScenarioIcon/tex_cul101010_common_word_a.PNG";
			case 5:
				return "UI/Icon/ScenarioIcon/tex_cul101010_common_word_s.PNG";
			case 6:
				return "UI/Icon/ScenarioIcon/tex_cul101010_common_word_ss.PNG";
			}
		}
		return "";
	}
}
