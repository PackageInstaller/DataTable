public class LoginGoogle
{
	public readonly string webClientId = "521253415411-dhnsb32551gj0hspecs2r5uog0mau107.apps.googleusercontent.com";

	public static string lastLoginRstUserId;

	public static string lastLoginRstEmail;

	private static LoginGoogle _inst;

	public static LoginGoogle Inst
	{
		get
		{
			if (_inst == null)
			{
				LoginGoogle loginGoogle = new LoginGoogle();
				loginGoogle.Init();
				_inst = loginGoogle;
			}
			return _inst;
		}
	}

	public void Init()
	{
		LoginGoogleHelper.Init(webClientId);
	}

	public void OnSignIn(OnLogon3rdSuccess fSuccess, CallBackString fFailed, CallBackVoid fCancel)
	{
		LoginGoogleHelper.Inst.OnSignIn((string uid3rd, string nickName3rd, string ext) =>
		{
			lastLoginRstUserId = uid3rd;
			lastLoginRstEmail = nickName3rd;
			fSuccess(uid3rd, uid3rd, ext);
		}, (string err) =>
		{
			fFailed(string.Empty);
		}, () =>
		{
			fCancel();
		});
	}

	public void OnSignOut()
	{
		LoginGoogleHelper.Inst.OnSignOut();
	}

	public void OnDisconnect()
	{
		LoginGoogleHelper.Inst.OnDisconnect();
	}

	public void OnSignInSilently()
	{
		LoginGoogleHelper.Inst.OnSignInSilently();
	}

	public void OnGamesSignIn()
	{
		LoginGoogleHelper.Inst.OnGamesSignIn();
	}
}
