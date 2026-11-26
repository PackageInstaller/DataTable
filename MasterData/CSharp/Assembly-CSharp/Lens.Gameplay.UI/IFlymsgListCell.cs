using System;

namespace Lens.Gameplay.UI;

public interface IFlymsgListCell<TMsg>
{
	Action OnNext { get; set; }

	Action OnEnd { get; set; }

	void Show(TMsg msg);
}
