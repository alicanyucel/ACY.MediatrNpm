namespace ACY.Mediatr;

public interface IRequest { }
public interface IRequestHanler<TRequest> where TRequest : IRequest { }
