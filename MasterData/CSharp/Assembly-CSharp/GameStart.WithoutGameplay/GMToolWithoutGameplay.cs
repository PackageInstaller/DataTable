using Lens.Gameplay.Modules.Azur;
using Lens.Tools.RuntimeDebug;

namespace GameStart.WithoutGameplay;

public class GMToolWithoutGameplay
{
	private GameStartWithoutGameplay m_GameStart;

	public void Init(GameStartWithoutGameplay gameStart)
	{
		m_GameStart = gameStart;
		RuntimeDebugActionHelper.RegisterToggle("幽灵模式", "Touch(1)旋转", GetEnableSecondTouch, SetEnableSecondTouch);
		RuntimeDebugActionHelper.RegisterInput("幽灵模式", "添加物件", OnCreateItem);
	}

	private void OnCreateItem(string content)
	{
		if (!int.TryParse(content, out var _))
		{
			WorldAdapter.ShowFlyMsg("无法在此处创建", isWordsKey: false, null, 2f);
		}
	}

	private bool GetEnableSecondTouch()
	{
		return m_GameStart.control.EnableSecondTouch;
	}

	private void SetEnableSecondTouch(bool value)
	{
		m_GameStart.control.EnableSecondTouch = value;
	}
}
