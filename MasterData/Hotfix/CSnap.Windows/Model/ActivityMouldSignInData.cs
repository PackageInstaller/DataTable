namespace Model;

public struct ActivityMouldSignInData(int signid, int actid, int funcIndex = 0)
{
	public int signinId = signid;

	public int actId = actid;

	public int FuncIndex = funcIndex;
}
