namespace IQIGame.Onigao.Framework;

public interface IProcedure
{
	void OnInit(ProcedureFSM mgr);

	void OnEnter();

	void OnUpdate(float deltaTime, float unscaledDeltaTime);

	void OnLeave();

	void OnDestroy();
}
