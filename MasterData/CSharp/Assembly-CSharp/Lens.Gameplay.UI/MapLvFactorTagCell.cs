using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class MapLvFactorTagCell : UIModule
{
	private const string IMG_BG = "img_bg";

	private const string TXT_NAME = "txt_Name";

	private const string DEL_SIGN = "delSign";

	private LImageBinderWrapColor m_imgBg;

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private GameObjectBinderWrapBool m_delSign;

	private static readonly Color s_bgNormal = Color.white;

	private static readonly Color s_bgRemoved = new Color(0.55f, 0.55f, 0.55f, 1f);

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgBg = new LImageBinderWrapColor("img_bg", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_Name", bind);
		m_delSign = new GameObjectBinderWrapBool("delSign", bind);
	}

	public override void Created()
	{
	}

	public void SetData(in MapLvFactorTagCellData data)
	{
		bool isRemoved = data.IsRemoved;
		m_imgBg.Value = (isRemoved ? s_bgRemoved : s_bgNormal);
		m_delSign.Value = isRemoved;
		string text = RarityToTextColorHex(data.Rarity).TrimStart('#');
		string text2 = data.DisplayName ?? string.Empty;
		text2 = text2.Replace("<", "<\u200b");
		m_txtName.Value = "<color=#" + text + ">" + text2 + "</color>";
	}

	private static string RarityToTextColorHex(int rarity)
	{
		return rarity switch
		{
			1 => "#d4a574", 
			2 => "#c896ff", 
			3 => "#7ec8ff", 
			_ => "#e0e0e0", 
		};
	}
}
