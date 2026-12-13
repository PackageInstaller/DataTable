namespace BlackJack.ProjectU.Other;

public interface IClassPoolObj
{
	ClassPool creater { get; set; }

	object releaser { get; set; }

	void OnFetch();

	void OnRelease();
}
