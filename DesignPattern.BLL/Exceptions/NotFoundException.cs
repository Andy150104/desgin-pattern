namespace DesignPattern.BLL.Exceptions;

public class NotFoundException(string message) : Exception(message)
{
}
