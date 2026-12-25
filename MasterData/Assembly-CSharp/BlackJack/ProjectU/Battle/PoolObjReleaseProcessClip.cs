using BlackJack.ProjectU.Other;

namespace BlackJack.ProjectU.Battle;

public class PoolObjReleaseProcessClip : ProcessClip
{
	public IClassPoolObj obj;

	public static PoolObjReleaseProcessClip Create(IClassPoolObj p1)
	{
		PoolObjReleaseProcessClip poolObjReleaseProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<PoolObjReleaseProcessClip>();
		poolObjReleaseProcessClip.obj = p1;
		return poolObjReleaseProcessClip;
	}

	protected override void OnStartClip()
	{
		if (obj != null)
		{
			obj.Release();
		}
		End();
	}

	public override void OnRelease()
	{
		obj = null;
	}
}
