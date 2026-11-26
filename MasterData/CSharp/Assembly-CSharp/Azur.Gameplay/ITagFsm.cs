using Lens.Framework;

namespace Azur.Gameplay;

public interface ITagFsm : IClass
{
	ITagState tagState { get; set; }

	void OnEnter();

	void OnLeave();
}
