using System;
using Cysharp.Threading.Tasks;

namespace IQIGame.Onigao.HotUpdate;

public interface IPatchLogic : IDisposable
{
	UniTask Run(PatchLogicContext patchContext);
}
