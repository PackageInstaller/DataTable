using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Drama;

public class DramaSequenceProcessAction : DramaSequence
{
	public DramaBase CreateDrama(ActionProcess p1, bool p2 = true)
	{
		DramaBase.E_DramaType p3 = ActionProcess2DramaType(p1.Type);
		DramaBase dramaBase = CreateDrama(p3);
		if (dramaBase != null)
		{
			dramaBase.SetDataFromActionProcess(p1);
			if (p2)
			{
				dramaBase.ParseData();
			}
		}
		return dramaBase;
	}

	protected DramaBase.E_DramaType ActionProcess2DramaType(ProcessType p1)
	{
		return p1 switch
		{
			ProcessType.ProcessType_CameraFade => DramaBase.E_DramaType.E_CameraFade, 
			ProcessType.ProcessType_CameraShake => DramaBase.E_DramaType.E_CameraShake, 
			_ => DramaBase.E_DramaType.E_Illegal, 
		};
	}
}
