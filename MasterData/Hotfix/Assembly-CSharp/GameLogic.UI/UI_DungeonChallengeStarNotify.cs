using System.Collections.Generic;
using GameLogic.Helper;

namespace GameLogic.UI;

public class UI_DungeonChallengeStarNotify : UIBase
{
	public UILabel uiLabel_text;

	private List<VecStrInt> _listText = new List<VecStrInt>();

	private int _nowType = -1;

	protected override void setupDelegateCmd()
	{
		registerDelegateFunc(new UICmd_UI_LevelChallengeStarNotify__SetContent(cmd_SetContent));
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		_nowType = -1;
		uiLabel_text.text = string.Empty;
	}

	private void cmd_SetContent(int in_type, string in_text)
	{
		if (_listText.Count == 0 && uiLabel_text.text == string.Empty)
		{
			return;
		}
		if (_nowType == in_type)
		{
			uiLabel_text.text = in_text;
			return;
		}
		for (int num = _listText.Count - 1; num >= 0; num--)
		{
			if (_listText.get_Item(num).y == in_type)
			{
				_listText.RemoveAt(num);
				break;
			}
		}
		_listText.Add(new VecStrInt(in_text, in_type));
	}
}
