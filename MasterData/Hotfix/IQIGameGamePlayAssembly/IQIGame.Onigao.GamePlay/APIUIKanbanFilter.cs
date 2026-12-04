using CfgTable;

namespace IQIGame.Onigao.GamePlay;

public class APIUIKanbanFilter
{
	public static string GetSkinTypeName(SkinType type)
	{
		return type switch
		{
			SkinType.Normal => UIAPI.GetText(1000014), 
			SkinType.Theme => UIAPI.GetText(1000131), 
			SkinType.Vow => UIAPI.GetText(1000015), 
			SkinType.Whisper => "CG", 
			SkinType.Fashion => UIAPI.GetText(1000016), 
			_ => "", 
		};
	}
}
