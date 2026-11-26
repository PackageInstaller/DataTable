namespace Lens.Framework.UI;

public interface IListBinderHelper
{
	IListBinderHelper next { get; set; }

	void OnDestroy();
}
