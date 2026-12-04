using CSnap.Core;
using CSnap.UIFramework;
using ProtoObject;

namespace CSnap.Client;

public class UIUserInfoParamData : IParameterData, IRecycle
{
	public int tabIndex;

	public UserBaseSimpleShow userBaseSimple;

	public void OnDestroy()
	{
	}

	public void OnGet()
	{
		tabIndex = 0;
		userBaseSimple = null;
	}

	public void OnRelease()
	{
		tabIndex = 0;
		userBaseSimple = null;
	}
}
