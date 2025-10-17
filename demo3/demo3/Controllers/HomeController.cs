using Microsoft.AspNetCore.Mvc;

namespace demo3.Controllers
{
    public class HomeController : Controller
    {
        /// <summary>
        /// 计算参数结果
        /// </summary>
        /// <param name="num1"></param>
        /// <param name="num2"></param>
        /// <returns></returns>
        public double Division(int num1, int num2)
        {
            double result = num1 / num2;

            return result;
        }
    }
}
