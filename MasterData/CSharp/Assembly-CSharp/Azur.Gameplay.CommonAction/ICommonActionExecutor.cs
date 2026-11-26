using System.Collections.Generic;
using Lens.Framework;

namespace Azur.Gameplay.CommonAction;

public interface ICommonActionExecutor : IClass
{
	void Init(List<ICommonActionData> data);

	void Init(List<CommonActionDataBase> data);

	void Init(ICommonActionData data);

	void Start();

	void Update(float deltaTime);

	void Stop();

	void Dispose();

	void SetBlackBoard<T>(string name, T value);

	bool GetBlackBoard<T>(string name, out T value);

	bool IsRunning();
}
