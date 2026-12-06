public class RoleCreateSceneData
{
	public LoginSuccussData loginRstData;

	public LoadingCircle loadingCircle;

	public RoleCreateSceneData(LoginSuccussData loginRstData, LoadingCircle loadingCircle = null)
	{
		this.loginRstData = loginRstData;
		this.loadingCircle = loadingCircle;
	}
}
