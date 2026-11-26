using Azur.Gameplay.Core;

namespace Azur.Gameplay.StatisticPoint;

public class StatisticStoryTextOption : IStatistic
{
	public int story_text_id;

	public int story_text_type;

	public int option;

	public int story_scene_type;

	public int StoryTextId
	{
		set
		{
			story_text_id = value;
		}
	}

	public int StoryTextType
	{
		set
		{
			story_text_type = value;
		}
	}

	public int Option
	{
		set
		{
			option = value;
		}
	}

	public int Type
	{
		set
		{
			story_scene_type = value;
		}
	}

	public void SetVarData(VarList vars)
	{
		story_text_id = vars.GetInt(0);
		story_text_type = vars.GetInt(1);
		option = vars.GetInt(2);
		story_scene_type = vars.GetInt(3);
	}

	public void Clear()
	{
		story_text_id = 0;
		story_text_type = 0;
		option = 0;
		story_scene_type = 0;
	}
}
