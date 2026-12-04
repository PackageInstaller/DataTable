using Cysharp.Threading.Tasks;

namespace CSnap.Client;

public interface IVFXCheckTask
{
	UniTask CheckAndFix();
}
