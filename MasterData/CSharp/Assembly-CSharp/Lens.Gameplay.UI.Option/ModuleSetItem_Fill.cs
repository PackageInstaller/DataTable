using Azur.Gameplay.Table;
using Lens.Gameplay.Setting;

namespace Lens.Gameplay.UI.Option;

public class ModuleSetItem_Fill : ModuleSetItemBase
{
	private const string TYPE10_FILL_AMOUNT_H = "type10FillAmountH";

	private const string TYPE10_FILL_AMOUNT_M = "type10FillAmountM";

	private const string TYPE10_FILL_AMOUNT_L = "type10FillAmountL";

	private const string TYPE10_FILL_TEXT = "type10FillText";

	private const string TYPE10_TEXT = "type10Text";

	private const string TYPE10_FILL_HIGHT = "type10FillHight";

	private const string TYPE10_FILL_MIDDLE = "type10FillMiddle";

	private const string TYPE10_FILL_LOW = "type10FillLow";

	private const string TYPE10_TIPS = "type10Tips";

	private const string TYPE10_TIPS_TEXT = "type10TipsText";

	private LImageBinderWrapFloat m_type10FillAmountH;

	private LImageBinderWrapFloat m_type10FillAmountM;

	private LImageBinderWrapFloat m_type10FillAmountL;

	private LTextMeshProUGUIBinderWrap<string> m_type10FillText;

	private LTextMeshProUGUIBinderWrap<string> m_type10Text;

	private GameObjectBinderWrapBool m_type10FillHight;

	private GameObjectBinderWrapBool m_type10FillMiddle;

	private GameObjectBinderWrapBool m_type10FillLow;

	private GameObjectBinderWrapBool m_type10Tips;

	private LTextMeshProUGUIBinderWrap<string> m_type10TipsText;

	private int lastLevel;

	public override void BindComponent()
	{
		base.BindComponent();
		m_type10FillAmountH = new LImageBinderWrapFloat("type10FillAmountH", bind);
		m_type10FillAmountM = new LImageBinderWrapFloat("type10FillAmountM", bind);
		m_type10FillAmountL = new LImageBinderWrapFloat("type10FillAmountL", bind);
		m_type10FillText = new LTextMeshProUGUIBinderWrap<string>("type10FillText", bind);
		m_type10Text = new LTextMeshProUGUIBinderWrap<string>("type10Text", bind);
		m_type10FillHight = new GameObjectBinderWrapBool("type10FillHight", bind);
		m_type10FillMiddle = new GameObjectBinderWrapBool("type10FillMiddle", bind);
		m_type10FillLow = new GameObjectBinderWrapBool("type10FillLow", bind);
		m_type10Tips = new GameObjectBinderWrapBool("type10Tips", bind);
		m_type10TipsText = new LTextMeshProUGUIBinderWrap<string>("type10TipsText", bind);
	}

	public override void InitShow()
	{
	}

	public override void RefreshShow()
	{
		if (!(settingItem is SettingItemFill settingItemFill))
		{
			return;
		}
		float fillValue = settingItemFill.GetFillValue(out var leftStr, out var rightStr, out var colorLevel);
		m_type10FillAmountH.Value = fillValue;
		m_type10FillAmountM.Value = fillValue;
		m_type10FillAmountL.Value = fillValue;
		if (string.IsNullOrEmpty(leftStr) && string.IsNullOrEmpty(rightStr))
		{
			m_type10FillText.Value = "";
		}
		else if (!string.IsNullOrEmpty(leftStr))
		{
			m_type10FillText.Value = leftStr;
		}
		else
		{
			m_type10FillText.Value = leftStr + "/" + rightStr;
		}
		m_type10TipsText.Value = "";
		switch (colorLevel)
		{
		case 1:
			m_type10FillLow.Value = true;
			m_type10FillMiddle.Value = false;
			m_type10FillHight.Value = false;
			m_type10Tips.Value = false;
			m_type10Text.Value = "<color=#27ae89>" + TDWordsTable.Get("ui_setup_low") + "</color>";
			break;
		case 2:
			m_type10FillLow.Value = false;
			m_type10FillMiddle.Value = true;
			m_type10FillHight.Value = false;
			m_type10Tips.Value = false;
			m_type10Text.Value = "<color=#df801b>" + TDWordsTable.Get("ui_setup_medium") + "</color>";
			break;
		case 3:
			m_type10FillLow.Value = false;
			m_type10FillMiddle.Value = false;
			m_type10FillHight.Value = true;
			m_type10Tips.Value = true;
			m_type10Text.Value = "<color=#df801b>" + TDWordsTable.Get("ui_setup_high") + "</color>";
			if (settingItem.settingType == SettingType.GraphicsMemory)
			{
				m_type10TipsText.Value = TDWordsTable.Get("notice_setup_graphic_memory_suggestion");
			}
			else if (settingItem.settingType == SettingType.DeviceLoad && fillValue > 0.9f)
			{
				m_type10Tips.Value = false;
			}
			else
			{
				m_type10Tips.Value = false;
			}
			break;
		}
	}
}
