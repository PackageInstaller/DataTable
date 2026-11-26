using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class ModuleHeroProfession : UIModule
{
	private const string IMG_PROFESSION_ICON = "img_professionIcon";

	private const string TXT_PROFESSION = "txt_profession";

	private const string IMG_BG = "img_bg";

	private LImageBinderWrap<string> m_imgProfessionIcon;

	private LTextMeshProUGUIBinderWrap<string> m_txtProfession;

	private LImageBinderWrap<string> m_imgBg;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgProfessionIcon = new LImageBinderWrap<string>("img_professionIcon", bind);
		m_txtProfession = new LTextMeshProUGUIBinderWrap<string>("txt_profession", bind);
		m_imgBg = new LImageBinderWrap<string>("img_bg", bind);
	}

	public override void Created()
	{
	}

	public bool SetData(int id, DataConst.ResType type = DataConst.ResType.hero)
	{
		bool result = true;
		int num = 0;
		switch (type)
		{
		case DataConst.ResType.hero:
		{
			TDHero data2 = TDBaseTable<TDHeroTable, TDHero, int>.GetData(id);
			if (data2 != null)
			{
				num = data2.position;
				data2.element.ToString();
			}
			else
			{
				MJLog.LogError("Hero not found: {0}", id);
			}
			break;
		}
		case DataConst.ResType.soulessence:
		{
			TDSoulessence data = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(id);
			if (data != null)
			{
				num = data.validProfession;
			}
			else
			{
				MJLog.LogError("Soulessence not found: {0}", id);
			}
			break;
		}
		}
		TDProfession data3 = TDBaseTable<TDProfessionTable, TDProfession, int>.GetData(num);
		if (data3 != null)
		{
			if (data3.icon != null && data3.icon.Length > 1)
			{
				m_imgProfessionIcon.Value = data3.icon[1];
			}
			else
			{
				MJLog.LogError("Profession icon not found: {0}", num);
			}
			m_txtProfession.Value = data3.name.value;
		}
		else
		{
			result = false;
		}
		return result;
	}
}
