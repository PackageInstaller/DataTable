namespace BlackJack.ProjectU.Other;

public class ClassPoolObj : IClassPoolObj
{
	public ClassPool creater { get; set; }

	public object releaser { get; set; }

	public virtual void OnFetch()
	{
	}

	public virtual void OnRelease()
	{
	}
}
