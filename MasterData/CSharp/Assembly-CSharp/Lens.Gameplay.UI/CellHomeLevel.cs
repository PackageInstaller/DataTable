using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.UI.Home;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellHomeLevel : UIModule
{
	protected const string BTN_CELL = "btnCell";

	protected const string IMG_N_QLT_SP_NAME = "img_n_qltSpName";

	protected const string GO_N_GOT = "go_n_got";

	protected const string TXT_N_LEVEL = "txt_n_level";

	protected const string IMG_S_QLT_SP_NAME = "img_s_qltSpName";

	protected const string GO_S_GOT = "go_s_got";

	protected const string TXT_S_LEVEL = "txt_s_level";

	protected const string COLOR_STYLE_N = "color_style_n";

	protected const string COLOR_STYLE_S = "color_style_s";

	protected LButtonBinderWrap<UnityAction> m_btnCell;

	protected LImageBinderWrap<string> m_imgNQltSpName;

	protected GameObjectBinderWrapBool m_goNGot;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNLevel;

	protected LImageBinderWrap<string> m_imgSQltSpName;

	protected GameObjectBinderWrapBool m_goSGot;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSLevel;

	protected LTextMeshProUGUIBinderWrap<string> m_colorStyleN;

	protected LTextMeshProUGUIBinderWrap<string> m_colorStyleS;

	protected const string ST_SELECT = "st_select";

	protected const string TMP_N_LEVEL = "tmp_n_level";

	protected const string TMP_S_LEVEL = "tmp_s_level";

	protected const string GROUP = "group";

	protected const string ANI_SELECT = "aniSelect";

	protected LUIStateController m_stSelect;

	protected LTextMeshProUGUI m_tmpNLevel;

	protected LTextMeshProUGUI m_tmpSLevel;

	protected CanvasGroup m_group;

	protected Animation m_aniSelect;

	private TDHomeLevel data;

	private bool isSelected;

	private LUIStateController stSelect;

	private const string st_select = "Select";

	private const string st_unselect = "Unselect";

	private bool allowGray;

	public override void BindComponent()
	{
		base.BindComponent();
		m_stSelect = bind.GetComponent<LUIStateController>("st_select");
		m_tmpNLevel = bind.GetComponent<LTextMeshProUGUI>("tmp_n_level");
		m_tmpSLevel = bind.GetComponent<LTextMeshProUGUI>("tmp_s_level");
		m_group = bind.GetComponent<CanvasGroup>("group");
		m_aniSelect = bind.GetComponent<Animation>("aniSelect");
		m_btnCell = new LButtonBinderWrap<UnityAction>("btnCell", bind);
		m_imgNQltSpName = new LImageBinderWrap<string>("img_n_qltSpName", bind);
		m_goNGot = new GameObjectBinderWrapBool("go_n_got", bind);
		m_txtNLevel = new LTextMeshProUGUIBinderWrap<string>("txt_n_level", bind);
		m_imgSQltSpName = new LImageBinderWrap<string>("img_s_qltSpName", bind);
		m_goSGot = new GameObjectBinderWrapBool("go_s_got", bind);
		m_txtSLevel = new LTextMeshProUGUIBinderWrap<string>("txt_s_level", bind);
		m_colorStyleN = new LTextMeshProUGUIBinderWrap<string>("color_style_n", bind);
		m_colorStyleS = new LTextMeshProUGUIBinderWrap<string>("color_style_s", bind);
	}

	public override void Created()
	{
		stSelect = bind.GetComponent<LUIStateController>("st_select");
		m_btnCell.Add = OnSelect;
	}

	public void SetDataByLevel(int level, bool hideGot = true, bool smallIcon = false)
	{
		data = TDBaseTable<TDHomeLevelTable, TDHomeLevel, int>.GetData(level);
		if (data == null)
		{
			return;
		}
		m_txtNLevel.Value = data.id.ToString();
		m_txtSLevel.Value = m_txtNLevel.Value;
		bool flag = !hideGot && level <= StoreManager.GetStore<HomeStore>().LevelModule.GetCurHomeLevel();
		m_goNGot.Value = flag;
		m_goSGot.Value = flag;
		if (data.level_icon == null)
		{
			return;
		}
		string value = data.level_icon[0];
		if (smallIcon)
		{
			value = data.level_icon[0].Replace(".png", "_small.png");
		}
		m_imgNQltSpName.Value = value;
		m_imgSQltSpName.Value = value;
		if (allowGray)
		{
			if (flag)
			{
				m_group.alpha = 1f;
			}
			else
			{
				m_group.alpha = 0.6f;
			}
		}
		if (data.level_color == null)
		{
			return;
		}
		int num = data.level_color.IndexOf('|');
		Color color;
		if (num < 0)
		{
			MJLog.LogError("[家园等级] home_level level_color配置出错，level:{0} - {1}", level, data.level_color, ELogModule.Home);
		}
		else if (ColorUtility.TryParseHtmlString(data.level_color.Substring(0, num), out color))
		{
			string level_color = data.level_color;
			int num2 = num + 1;
			if (ColorUtility.TryParseHtmlString(level_color.Substring(num2, level_color.Length - num2), out var color2))
			{
				m_tmpNLevel.SetColorGradient(color, color, color2, color2);
				m_tmpSLevel.SetColorGradient(color, color, color2, color2);
			}
		}
	}

	public void SetDataByIndex(int index, bool allowGray = false)
	{
		this.allowGray = allowGray;
		int level = index + 1;
		SetDataByLevel(level, hideGot: false);
	}

	private void OnSelect()
	{
		Select();
		Emit(PageHomeLevelDetail.E_Event.SelectLevel, data.id - 1);
	}

	internal void Select()
	{
		stSelect.SetToUIState("Select");
	}

	internal void PlaySelectAnimation(string name)
	{
		if (!(m_aniSelect == null))
		{
			m_aniSelect.Play(name);
		}
	}

	public void UnSelect()
	{
		stSelect.SetToUIState("Unselect");
	}
}
