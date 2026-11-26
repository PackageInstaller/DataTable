using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellRogueCarp : UIModule
{
	private const string IMG_QUALITY = "imgQuality";

	private const string IMG_ELEMENT = "imgElement";

	private const string IMG_ICON = "imgIcon";

	private const string TXT_NAME = "txtName";

	private const string BTN_ITEM = "btnItem";

	private const string IMG_STAR = "imgStar";

	private LImage m_imgQuality;

	private LImage m_imgElement;

	private LImage m_imgIcon;

	private LTextMeshProUGUI m_txtName;

	private LButton m_btnItem;

	private LImage m_imgStar;

	public Action<CellRogueCarp> OnClickCallBack;

	private const string tmpTxtQuality = "UI/Page/Rogue/tex_rogueingame_iconbg_hq_";

	public int id { get; private set; }

	private string GetQualityTex(int qualityID)
	{
		return "UI/Page/Rogue/tex_rogueingame_iconbg_hq_" + (qualityID + 1);
	}

	public override void Created()
	{
		m_imgQuality = bind.GetComponent<LImage>("imgQuality");
		m_imgElement = bind.GetComponent<LImage>("imgElement");
		m_imgIcon = bind.GetComponent<LImage>("imgIcon");
		m_txtName = bind.GetComponent<LTextMeshProUGUI>("txtName");
		m_btnItem = bind.GetComponent<LButton>("btnItem");
		m_imgStar = bind.GetComponent<LImage>("imgStar");
		m_btnItem.onClick.AddListener(OnClickItem);
	}

	public override void Destroy()
	{
		base.Destroy();
		m_btnItem.onClick.RemoveAllListeners();
	}

	private void OnClickItem()
	{
		OnClickCallBack?.Invoke(this);
	}

	public void SetCarpID(int id)
	{
		this.id = id;
		TDRogueCarp data = TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetData(id);
		if (data != null)
		{
			m_txtName.text = data.name.value;
			m_imgQuality.LoadSprite(GetQualityTex(data.quality));
			m_imgIcon.LoadSprite(data.bigicon[0]);
			TDRogueCarptype data2 = TDBaseTable<TDRogueCarptypeTable, TDRogueCarptype, int>.GetData(data.type);
			if (data2 != null)
			{
				m_imgElement.LoadSprite(data2.littleicon[0]);
			}
		}
		m_imgStar.gameObject.SetActive(value: false);
	}

	public void SetStar(bool visible, bool highLight)
	{
		m_imgStar.gameObject.SetActive(visible);
		if (visible)
		{
			m_imgStar.color = (highLight ? Color.white : new Color(0f, 0f, 0f, 60f / 255f));
		}
	}

	public void SetEnable(bool enable)
	{
		CanvasGroup component = gameObject.GetComponent<CanvasGroup>();
		if (component != null)
		{
			component.alpha = (enable ? 1f : 0.5f);
		}
		m_btnItem.enabled = enable;
	}
}
