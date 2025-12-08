using Ninject;
using CosmeticApp.Logic;
using CosmeticApp.Presenter;
using CosmeticApp.Shared;

namespace CosmeticApp.Bootstrap
{
    public static class ApplicationRunner
    {
        public static CosmeticPresenter CreatePresenter(ICosmeticView view, string repositoryType = "EntityFramework")
        {
            var kernel = new StandardKernel(new RepositoryModule(repositoryType));
            var logic = kernel.Get<ICosmeticLogic>();
            return new CosmeticPresenter(view, logic);
        }
    }
}