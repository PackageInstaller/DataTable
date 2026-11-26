using Lens.Framework;

namespace Lens.Gameplay.Managers;

public interface ITokenSetter : ISetter, IClass
{
	long tokenId { get; }
}
