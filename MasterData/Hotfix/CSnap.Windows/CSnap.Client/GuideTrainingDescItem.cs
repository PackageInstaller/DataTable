using CSnap.Gameplay;
using CSnap.UIFramework;
using cfg.client;

namespace CSnap.Client;

public class GuideTrainingDescItem : AUIItemView
{
	private MonoGuideTrainingDescItem _monoData;

	protected override void OnInit()
	{
	}

	public void SetData(int infoId, int index)
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoGuideTrainingDescItem>();
		}
		InfoHintWindow infoHintWindow = PbConfigManager.GetTables().TbInfoHintWindow.Get(infoId);
		if (infoId != 0 && infoHintWindow != null)
		{
			UIUtils.SetImageAsync(infoHintWindow.Icon, _monoData.rawimgDesc);
			if (infoHintWindow.Tittle != 0)
			{
				_monoData.txtTitle.SetText((uint)infoHintWindow.Tittle.Value);
			}
			else
			{
				_monoData.txtTitle.SetText("");
			}
			_monoData.txtDesc.SetText((uint)infoHintWindow.Content.Value);
			if (index < 9)
			{
				_monoData.txtNum.SetText($"0{index + 1}");
			}
			else
			{
				_monoData.txtNum.SetText(IntToStringCache.ToStringCached(index));
			}
		}
	}
}
