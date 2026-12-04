using cfg.client;

namespace CSnap.Client;

public class NavigateBase
{
	public virtual void OnInit()
	{
	}

	public virtual bool DoNavigate(int navId)
	{
		return false;
	}

	public virtual bool DoNavigate(Navigate tbNavigate)
	{
		return false;
	}

	public virtual bool DoCustomNavigate(string param1, string param2)
	{
		int param3 = 0;
		int param4 = 0;
		if (!string.IsNullOrEmpty(param1) && int.TryParse(param1, out var result))
		{
			param3 = result;
		}
		if (!string.IsNullOrEmpty(param2) && int.TryParse(param2, out var result2))
		{
			param4 = result2;
		}
		DoCustomNavigate(param3, param4);
		return false;
	}

	public virtual bool DoCustomNavigate(int param1, int param2)
	{
		return false;
	}
}
