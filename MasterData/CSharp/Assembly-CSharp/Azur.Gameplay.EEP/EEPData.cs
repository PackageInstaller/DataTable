using Lens.Gameplay.UI;
using Protocal.Cs;

namespace Azur.Gameplay.EEP;

public class EEPData : IStoreData<EcologyEvent>
{
	public int id;

	public int templateId;

	public uint step;

	public uint status;

	public void Populate(EcologyEvent data)
	{
		if (data.ShouldSerializeId())
		{
			id = (int)data.id;
		}
		if (data.ShouldSerializeTemplateId())
		{
			templateId = (int)data.templateId;
		}
		step = data.step;
		status = data.status;
	}
}
