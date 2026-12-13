using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Drama;

public class DramaSequenceProcessAction : DramaSequence
{
	public DramaBase CreateDrama(ActionProcess _1, bool _1 = true)
	{
		DramaBase.E_DramaType e_DramaType = ActionProcess2DramaType(_1.Type);
		DramaBase dramaBase = CreateDrama(e_DramaType);
		if (dramaBase != null)
		{
			dramaBase.SetDataFromActionProcess(_1);
			if (_1)
			{
				dramaBase.ParseData();
			}
		}
		return dramaBase;
	}

	protected DramaBase.E_DramaType ActionProcess2DramaType(ProcessType _1)
	{
		return _1 switch
		{
			ProcessType.ProcessType_CameraFade => DramaBase.E_DramaType.E_CameraFade, 
			ProcessType.ProcessType_CameraShake => DramaBase.E_DramaType.E_CameraShake, 
			_ => DramaBase.E_DramaType.E_Illegal, 
		};
	}
}
