using BlackJack.BJFramework.Runtime.Prefab;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GMCaptureFileInfoItemUI : ScrollItemBaseUIController
{
	public GMCaptureFileInfo m_itemData;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./text0", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_indexText;

	[AutoBind("./text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_dirNametext;

	[AutoBind("./text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_fileNameText;

	[AutoBind("./SelectButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_selectBtn;

	[AutoBind("./DeleteButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_deleteBtn;

	[AutoBind("./text3", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_isCurrentText;

	public void SetItemData(GMCaptureFileInfo p1)
	{
		m_itemData = p1;
		if (p1 == null)
		{
			this.SetActiveSafely(p2: false);
			return;
		}
		this.SetActiveSafely(p2: true);
		m_image.SetColorSafely(p1.IsSelected ? Color.red : Color.white);
		m_image.SetAlpha((m_itemIndex % 2 == 0) ? 0.5f : 0.25f);
		m_indexText.text = m_itemIndex.ToString();
		m_dirNametext.text = p1.DirName;
		m_fileNameText.text = p1.FileName;
		m_isCurrentText.SetActiveSafely(p1.IsCurrentGame);
	}
}
