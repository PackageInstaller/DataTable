using CSnap.UIFramework;

namespace CSnap.Client;

public class GuideOperationSkipTeachItem : AUIItemView
{
	public UITextMeshPro indexText;

	public UITextMeshPro titleText;

	public UITextMeshPro contentText;

	public void OnUpdateCell(GuideOperateContent contentData, int index)
	{
		indexText.text = (index + 1).ToString();
		titleText.SetTBText(contentData.Title);
		contentText.SetTBText(contentData.Content);
		StaticLayoutGroup component = gameObject.GetComponent<StaticLayoutGroup>();
		if (component != null)
		{
			component.RefreshLayout();
		}
	}
}
