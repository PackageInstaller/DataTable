using Azur.Gameplay.Table;
using Lens.Framework.UI;

namespace Azur.Gameplay.UI;

public class CellPetKiboDuelTag : UIModule
{
	private LImage imgIcon;

	private LTextMeshProUGUI txtName;

	public override void Created()
	{
		imgIcon = bind.GetComponent<LImage>("tagIcon");
		txtName = bind.GetComponent<LTextMeshProUGUI>("tagName");
	}

	public void SetData(int id)
	{
		TDKiboDuelTag data = TDBaseTable<TDKiboDuelTagTable, TDKiboDuelTag, int>.GetData(id);
		if (!(data == null))
		{
			SetData(data);
		}
	}

	public void SetData(TDKiboDuelTag config)
	{
		if (config.tagIcon.Length != 0)
		{
			imgIcon.LoadSprite(config.tagIcon[0]);
		}
		txtName.text = config.tagName.value;
	}
}
