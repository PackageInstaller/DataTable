namespace Assets.Scripts.Gameplay.UI.Page.TeamMatch;

public interface ITeamMatchModuleBeh
{
	ModuleBehType BehType { get; }

	void Enter();

	void Exit();

	void ShowNode(bool isShow);

	void Destroy();

	void SecoUpdate(int value);

	int GetTime();
}
